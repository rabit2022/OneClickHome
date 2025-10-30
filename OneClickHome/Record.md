// 获取 MapMarkerManager.Icons 的Name
// icon_names:star,target,swords,Helmet,bone,toolbox,package,book,heart,paw,raven,point_scan
string[] icon_names = MapMarkerManager.Icons.Select(x => x.name).ToArray();
SLog.Log("icon_names: " + string.Join(",", icon_names));


