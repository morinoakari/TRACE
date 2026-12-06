using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VRC.SDKBase;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class TraceController : UdonSharpBehaviour {
 public Mesh[] guides; public Texture2D[] thumbnails; public string[] titles; public int[] categories; public string[] partNames;
 public Transform guideRoot; public MeshFilter meshFilter; public MeshRenderer guideRenderer;
 public RawImage preview; public RawImage[] cards; public TMP_Text[] cardLabels; public TMP_Text titleLabel,status,settings,partLabel,lockLabel;
 public Image[] difficultyButtons; public Color[] palette;
 [UdonSynced] public int selected=0,level=1,part=-1,colorIndex=0,operatorId=0;
 [UdonSynced] public float size=1,alpha=.25f,width=.002f;
 [UdonSynced] public Vector3 offset=Vector3.zero,angles=Vector3.zero;
 [UdonSynced] public bool shown=true,dashed=true,markers=false,partColors=false,poseLocked=false,controlLocked=false;
 private int page=0,pageOffset=0; private int[] slots=new int[6]; private Material material; private bool localHidden=false;
 private Vector3 basePosition; private bool initialized;
 private void Initialize(){if(initialized)return;basePosition=guideRoot.localPosition;material=guideRenderer.material;page=categories[Mathf.Clamp(selected,0,categories.Length-1)];initialized=true;}
 void Start(){Refresh();}
 public override void OnDeserialization(){Refresh();}
 public override bool OnOwnershipRequest(VRCPlayerApi requester,VRCPlayerApi newOwner){return !controlLocked||operatorId==0||newOwner.playerId==operatorId||!Utilities.IsValid(VRCPlayerApi.GetPlayerById(operatorId));}
 public override void OnOwnershipTransferred(VRCPlayerApi owner){if(owner.isLocal){operatorId=owner.playerId;RequestSerialization();}Refresh();}
 public override void OnPlayerLeft(VRCPlayerApi player){if(Networking.IsOwner(gameObject)&&operatorId==player.playerId){operatorId=0;controlLocked=false;RequestSerialization();}Refresh();}
 public void Claim(){if(controlLocked&&operatorId!=0&&operatorId!=Networking.LocalPlayer.playerId&&Utilities.IsValid(VRCPlayerApi.GetPlayerById(operatorId))){status.text="操作ロック中です。操作中の人に解除をお願いしてください。";return;}if(!Networking.IsOwner(gameObject))Networking.SetOwner(Networking.LocalPlayer,gameObject);if(Networking.IsOwner(gameObject)){operatorId=Networking.LocalPlayer.playerId;Save();}}
 private bool CanEdit(){if(!Utilities.IsValid(Networking.LocalPlayer)||!Networking.IsOwner(gameObject)||operatorId!=Networking.LocalPlayer.playerId){status.text="「操作する」を押してから変更してください。";return false;}return true;}
 private bool CanMove(){if(!CanEdit())return false;if(poseLocked){status.text="位置ロック中：お手本・位置・回転・サイズを固定しています。";return false;}return true;}
 private void Save(){RequestSerialization();Refresh();}
 public void Release(){if(!CanEdit())return;operatorId=0;controlLocked=false;Save();}
 public void ToggleControlLock(){if(!CanEdit())return;controlLocked=!controlLocked;Save();}
 public void TogglePoseLock(){if(!CanEdit())return;poseLocked=!poseLocked;Save();}
 public void Refresh(){
  Initialize();
  selected=Mathf.Clamp(selected,0,guides.Length-1);level=Mathf.Clamp(level,0,2);part=Mathf.Clamp(part,-1,5);
  guideRoot.localPosition=basePosition+offset;guideRoot.localRotation=Quaternion.Euler(angles);guideRoot.localScale=Vector3.one*Mathf.Clamp(size,.3f,3);
  meshFilter.sharedMesh=guides[selected];guideRenderer.enabled=shown&&!localHidden;
  Color c=palette[Mathf.Clamp(colorIndex,0,palette.Length-1)];c.a=Mathf.Clamp(alpha,.1f,.85f);material.SetColor("_Color",c);material.SetFloat("_Width",width/Mathf.Max(.3f,size));material.SetFloat("_Level",level);material.SetFloat("_Part",part);material.SetFloat("_Dash",dashed?1:0);material.SetFloat("_Markers",markers?1:0);material.SetFloat("_PartColors",partColors?1:0);
  preview.texture=thumbnails[selected];titleLabel.text=titles[selected];partLabel.text=part<0?"全体表示":((part+1)+" / 6　"+partNames[selected*6+part]);
  settings.text=(level==0?"EASY":level==1?"NORMAL":"HARD")+"　×"+size.ToString("F1")+"　線の濃さ "+Mathf.RoundToInt(alpha*100)+"%　線 "+(width*2000).ToString("F0")+"mm\n"+(dashed?"点線":"実線")+" ／ "+(markers?"始点あり":"始点なし")+" ／ "+(partColors?"パーツ色":"単色")+" ／ "+(localHidden?"自分だけ非表示":shown?"ガイド表示":"ガイド非表示");
  lockLabel.text=(poseLocked?"位置：固定":"位置：調整可")+" ／ "+(controlLocked?"操作：ロック":"操作：交代可");
  var user=VRCPlayerApi.GetPlayerById(operatorId);status.text=Utilities.IsValid(user)?"操作中："+user.displayName+"　（描画はみんなでできます）":"「操作する」で開始。ペンは別途用意してください。";
  for(int i=0;i<3;i++)difficultyButtons[i].color=i==level?new Color(.18f,.5f,.45f):new Color(.07f,.16f,.2f);
  RefreshCards();
 }
 private void RefreshCards(){int n=0,seen=0;for(int i=0;i<6;i++){slots[i]=-1;cards[i].texture=null;cardLabels[i].text="—";}for(int j=0;j<guides.Length;j++){if(categories[j]!=page)continue;if(seen++<pageOffset)continue;if(n>=6)break;slots[n]=j;cards[n].texture=thumbnails[j];cardLabels[n].text=titles[j];n++;}}
 private void Category(int n){page=n;pageOffset=0;RefreshCards();}
 public void CatalogNext(){int count=0;for(int i=0;i<categories.Length;i++)if(categories[i]==page)count++;if(pageOffset+6<count)pageOffset+=6;RefreshCards();}public void CatalogPrev(){pageOffset=Mathf.Max(0,pageOffset-6);RefreshCards();}public void Cat5(){Category(5);}public void Cat0(){Category(0);}public void Cat1(){Category(1);}public void Cat2(){Category(2);}public void Cat3(){Category(3);}public void Cat4(){Category(4);}
 private void Select(int slot){if(!CanMove()||slots[slot]<0)return;selected=slots[slot];part=-1;Save();}
 public void Select0(){Select(0);}public void Select1(){Select(1);}public void Select2(){Select(2);}public void Select3(){Select(3);}public void Select4(){Select(4);}public void Select5(){Select(5);}
 public void Easy(){if(!CanEdit())return;level=0;Save();}public void Normal(){if(!CanEdit())return;level=1;Save();}public void Hard(){if(!CanEdit())return;level=2;Save();}
 public void AllParts(){if(!CanEdit())return;part=-1;Save();}public void NextPart(){if(!CanEdit())return;part=(part+1)%6;Save();}public void PrevPart(){if(!CanEdit())return;part=(part+5)%6;Save();}
 public void ToggleShown(){if(!CanEdit())return;shown=!shown;Save();}public void LocalHide(){localHidden=!localHidden;Refresh();}
 public void ToggleDash(){if(!CanEdit())return;dashed=!dashed;Save();}public void ToggleMarkers(){if(!CanEdit())return;markers=!markers;Save();}public void TogglePartColors(){if(!CanEdit())return;partColors=!partColors;Save();}
 public void RandomGuide(){if(!CanMove())return;selected=Random.Range(0,guides.Length);part=-1;Save();}
 public void ResetSettings(){if(!CanEdit())return;level=1;alpha=.25f;width=.002f;colorIndex=0;shown=true;part=-1;markers=false;partColors=false;dashed=true;localHidden=false;if(!poseLocked){offset=Vector3.zero;angles=Vector3.zero;size=1;}Save();}
 private void Move(Vector3 d){if(!CanMove())return;offset=new Vector3(Mathf.Clamp(offset.x+d.x,-3,3),Mathf.Clamp(offset.y+d.y,-1,3),Mathf.Clamp(offset.z+d.z,-3,3));Save();}
 public void Left(){Move(new Vector3(-.05f,0,0));}public void Right(){Move(new Vector3(.05f,0,0));}public void Up(){Move(new Vector3(0,.05f,0));}public void Down(){Move(new Vector3(0,-.05f,0));}public void Forward(){Move(new Vector3(0,0,.05f));}public void Back(){Move(new Vector3(0,0,-.05f));}
 private void Turn(Vector3 d){if(!CanMove())return;angles+=d;Save();}
 public void YawL(){Turn(new Vector3(0,-15,0));}public void YawR(){Turn(new Vector3(0,15,0));}public void PitchL(){Turn(new Vector3(-15,0,0));}public void PitchR(){Turn(new Vector3(15,0,0));}public void RollL(){Turn(new Vector3(0,0,-15));}public void RollR(){Turn(new Vector3(0,0,15));}
 public void Smaller(){if(!CanMove())return;size=Mathf.Max(.3f,size-.1f);Save();}public void Larger(){if(!CanMove())return;size=Mathf.Min(3,size+.1f);Save();}
 public void Fainter(){if(!CanEdit())return;alpha=Mathf.Max(.1f,alpha-.1f);Save();}public void Brighter(){if(!CanEdit())return;alpha=Mathf.Min(.85f,alpha+.1f);Save();}public void Thinner(){if(!CanEdit())return;width=Mathf.Max(.001f,width-.001f);Save();}public void Thicker(){if(!CanEdit())return;width=Mathf.Min(.008f,width+.001f);Save();}
 private void ColorChoice(int i){if(!CanEdit())return;colorIndex=i;Save();}
 public void Color0(){ColorChoice(0);}public void Color1(){ColorChoice(1);}public void Color2(){ColorChoice(2);}public void Color3(){ColorChoice(3);}public void Color4(){ColorChoice(4);}public void Color5(){ColorChoice(5);}public void Color6(){ColorChoice(6);}public void Color7(){ColorChoice(7);}
}
