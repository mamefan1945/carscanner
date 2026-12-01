package defpackage;

import android.graphics.Bitmap;
import android.location.Location;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.maps.a0;
import com.google.android.gms.maps.b;
import com.google.android.gms.maps.b0;
import com.google.android.gms.maps.c;
import com.google.android.gms.maps.d;
import com.google.android.gms.maps.e;
import com.google.android.gms.maps.f;
import com.google.android.gms.maps.g;
import com.google.android.gms.maps.h;
import com.google.android.gms.maps.i;
import com.google.android.gms.maps.j;
import com.google.android.gms.maps.k;
import com.google.android.gms.maps.l;
import com.google.android.gms.maps.m;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.Circle;
import com.google.android.gms.maps.model.Feature;
import com.google.android.gms.maps.model.FeatureStyle;
import com.google.android.gms.maps.model.GroundOverlay;
import com.google.android.gms.maps.model.IndoorBuilding;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.Marker;
import com.google.android.gms.maps.model.PointOfInterest;
import com.google.android.gms.maps.model.Polygon;
import com.google.android.gms.maps.model.Polyline;
import com.google.android.gms.maps.model.a;
import com.google.android.gms.maps.n;
import com.google.android.gms.maps.o;
import com.google.android.gms.maps.p;
import com.google.android.gms.maps.q;
import com.google.android.gms.maps.r;
import com.google.android.gms.maps.s;
import com.google.android.gms.maps.t;
import com.google.android.gms.maps.v;
import com.google.android.gms.maps.w;
import com.google.android.gms.maps.x;
import com.google.android.gms.maps.y;
import com.google.android.gms.maps.z;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class wl2 extends jj2 {
    public final /* synthetic */ byte b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ wl2(String str, byte b) {
        super(str, (byte) 4);
        this.b = b;
    }

    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        ek3 aj3Var;
        vl2 xm3Var = null;
        tm3 jm3Var = null;
        ai3 sg3Var = null;
        qn2 qn2Var = null;
        mp2 ep2Var = null;
        ap2 po2Var = null;
        switch (this.b) {
            case 0:
                if (i == 1) {
                    ((m) this).c.onIndoorBuildingFocused();
                } else {
                    if (i != 2) {
                        return false;
                    }
                    IBinder strongBinder = parcel.readStrongBinder();
                    if (strongBinder != null) {
                        IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IIndoorBuildingDelegate");
                        xm3Var = iInterfaceQueryLocalInterface instanceof vl2 ? (vl2) iInterfaceQueryLocalInterface : new xm3(strongBinder, "com.google.android.gms.maps.model.internal.IIndoorBuildingDelegate", (byte) 3);
                    }
                    qz2.b(parcel);
                    ((m) this).c.onIndoorLevelActivated(new IndoorBuilding(xm3Var));
                }
                parcel2.writeNoException();
                return true;
            case 1:
                if (i != 1) {
                    return false;
                }
                wn2 wn2VarK1 = on2.k1(parcel.readStrongBinder());
                qz2.b(parcel);
                ((e) this).c.onInfoWindowClick(new Marker(wn2VarK1));
                parcel2.writeNoException();
                return true;
            case 2:
                if (i != 1) {
                    return false;
                }
                wn2 wn2VarK2 = on2.k1(parcel.readStrongBinder());
                qz2.b(parcel);
                ((g) this).c.onInfoWindowClose(new Marker(wn2VarK2));
                parcel2.writeNoException();
                return true;
            case 3:
                if (i != 1) {
                    return false;
                }
                wn2 wn2VarK3 = on2.k1(parcel.readStrongBinder());
                qz2.b(parcel);
                ((f) this).c.onInfoWindowLongClick(new Marker(wn2VarK3));
                parcel2.writeNoException();
                return true;
            case 4:
                if (i != 1) {
                    return false;
                }
                LatLng latLng = (LatLng) qz2.a(parcel, LatLng.CREATOR);
                qz2.b(parcel);
                ((b0) this).c.onMapClick(latLng);
                parcel2.writeNoException();
                return true;
            case 5:
                if (i != 1) {
                    return false;
                }
                ((l) this).c.onMapLoaded();
                parcel2.writeNoException();
                return true;
            case 6:
                if (i != 1) {
                    return false;
                }
                LatLng latLng2 = (LatLng) qz2.a(parcel, LatLng.CREATOR);
                qz2.b(parcel);
                ((b) this).c.onMapLongClick(latLng2);
                parcel2.writeNoException();
                return true;
            case 7:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 == null) {
                    aj3Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.maps.model.internal.IFeatureDelegate");
                    aj3Var = iInterfaceQueryLocalInterface2 instanceof ek3 ? (ek3) iInterfaceQueryLocalInterface2 : new aj3(strongBinder2);
                }
                qz2.b(parcel);
                a aVar = (a) this;
                Feature featureA = Feature.a(aj3Var);
                FeatureStyle style = featureA != null ? aVar.c.getStyle(featureA) : null;
                parcel2.writeNoException();
                if (style == null) {
                    parcel2.writeInt(0);
                } else {
                    parcel2.writeInt(1);
                    style.writeToParcel(parcel2, 1);
                }
                return true;
            case 8:
                if (i != 1) {
                    return false;
                }
                wn2 wn2VarK4 = on2.k1(parcel.readStrongBinder());
                qz2.b(parcel);
                boolean zOnMarkerClick = ((com.google.android.gms.maps.a) this).c.onMarkerClick(new Marker(wn2VarK4));
                parcel2.writeNoException();
                parcel2.writeInt(zOnMarkerClick ? 1 : 0);
                return true;
            case 9:
                if (i == 1) {
                    wn2 wn2VarK5 = on2.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    ((d) this).c.onMarkerDragStart(new Marker(wn2VarK5));
                } else if (i == 2) {
                    wn2 wn2VarK6 = on2.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    ((d) this).c.onMarkerDrag(new Marker(wn2VarK6));
                } else {
                    if (i != 3) {
                        return false;
                    }
                    wn2 wn2VarK7 = on2.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    ((d) this).c.onMarkerDragEnd(new Marker(wn2VarK7));
                }
                parcel2.writeNoException();
                return true;
            case 10:
                if (i != 1) {
                    return false;
                }
                boolean zOnMyLocationButtonClick = ((j) this).c.onMyLocationButtonClick();
                parcel2.writeNoException();
                ClassLoader classLoader = qz2.a;
                parcel2.writeInt(zOnMyLocationButtonClick ? 1 : 0);
                return true;
            case 11:
                if (i != 1) {
                    return false;
                }
                IObjectWrapper iObjectWrapperK1 = m81.k1(parcel.readStrongBinder());
                qz2.b(parcel);
                ((i) this).c.onMyLocationChange((Location) m81.l1(iObjectWrapperK1));
                parcel2.writeNoException();
                return true;
            case 12:
                if (i != 1) {
                    return false;
                }
                Location location = (Location) qz2.a(parcel, Location.CREATOR);
                qz2.b(parcel);
                ((k) this).c.onMyLocationClick(location);
                parcel2.writeNoException();
                return true;
            case 13:
                if (i != 1) {
                    return false;
                }
                PointOfInterest pointOfInterest = (PointOfInterest) qz2.a(parcel, PointOfInterest.CREATOR);
                qz2.b(parcel);
                ((t) this).c.onPoiClick(pointOfInterest);
                parcel2.writeNoException();
                return true;
            case 14:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 != null) {
                    IInterface iInterfaceQueryLocalInterface3 = strongBinder3.queryLocalInterface("com.google.android.gms.maps.model.internal.IPolygonDelegate");
                    po2Var = iInterfaceQueryLocalInterface3 instanceof ap2 ? (ap2) iInterfaceQueryLocalInterface3 : new po2(strongBinder3, "com.google.android.gms.maps.model.internal.IPolygonDelegate", (byte) 3);
                }
                qz2.b(parcel);
                ((q) this).c.onPolygonClick(new Polygon(po2Var));
                parcel2.writeNoException();
                return true;
            case 15:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder4 = parcel.readStrongBinder();
                if (strongBinder4 != null) {
                    IInterface iInterfaceQueryLocalInterface4 = strongBinder4.queryLocalInterface("com.google.android.gms.maps.model.internal.IPolylineDelegate");
                    ep2Var = iInterfaceQueryLocalInterface4 instanceof mp2 ? (mp2) iInterfaceQueryLocalInterface4 : new ep2(strongBinder4, "com.google.android.gms.maps.model.internal.IPolylineDelegate", (byte) 3);
                }
                qz2.b(parcel);
                ((r) this).c.onPolylineClick(new Polyline(ep2Var));
                parcel2.writeNoException();
                return true;
            case 16:
                if (i == 1) {
                    Bitmap bitmap = (Bitmap) qz2.a(parcel, Bitmap.CREATOR);
                    qz2.b(parcel);
                    ((s) this).c.onSnapshotReady(bitmap);
                } else {
                    if (i != 2) {
                        return false;
                    }
                    IObjectWrapper iObjectWrapperK2 = m81.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    ((s) this).c.onSnapshotReady((Bitmap) m81.l1(iObjectWrapperK2));
                }
                parcel2.writeNoException();
                return true;
            case 17:
                if (i == 1) {
                    ((c) this).c.onFinish();
                } else {
                    if (i != 2) {
                        return false;
                    }
                    ((c) this).c.onCancel();
                }
                parcel2.writeNoException();
                return true;
            case 18:
                if (i == 1) {
                    wn2 wn2VarK8 = on2.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    m81 m81Var = new m81(((h) this).c.getInfoWindow(new Marker(wn2VarK8)));
                    parcel2.writeNoException();
                    qz2.d(parcel2, m81Var);
                } else {
                    if (i != 2) {
                        return false;
                    }
                    wn2 wn2VarK9 = on2.k1(parcel.readStrongBinder());
                    qz2.b(parcel);
                    m81 m81Var2 = new m81(((h) this).c.getInfoContents(new Marker(wn2VarK9)));
                    parcel2.writeNoException();
                    qz2.d(parcel2, m81Var2);
                }
                return true;
            case 19:
                if (i == 1) {
                    IBinder strongBinder5 = parcel.readStrongBinder();
                    if (strongBinder5 != null) {
                        IInterface iInterfaceQueryLocalInterface5 = strongBinder5.queryLocalInterface("com.google.android.gms.maps.internal.IOnLocationChangeListener");
                        qn2Var = iInterfaceQueryLocalInterface5 instanceof qn2 ? (qn2) iInterfaceQueryLocalInterface5 : new qn2(strongBinder5, "com.google.android.gms.maps.internal.IOnLocationChangeListener", (byte) 3);
                    }
                    qz2.b(parcel);
                    ((v) this).c.activate(new n(qn2Var));
                } else {
                    if (i != 2) {
                        return false;
                    }
                    ((v) this).c.deactivate();
                }
                parcel2.writeNoException();
                return true;
            case 20:
                if (i != 1) {
                    return false;
                }
                CameraPosition cameraPosition = (CameraPosition) qz2.a(parcel, CameraPosition.CREATOR);
                qz2.b(parcel);
                ((w) this).c.onCameraChange(cameraPosition);
                parcel2.writeNoException();
                return true;
            case 21:
                if (i != 1) {
                    return false;
                }
                ((a0) this).c.onCameraIdle();
                parcel2.writeNoException();
                return true;
            case 22:
                if (i != 1) {
                    return false;
                }
                ((z) this).c.onCameraMoveCanceled();
                parcel2.writeNoException();
                return true;
            case 23:
                if (i != 1) {
                    return false;
                }
                ((y) this).c.onCameraMove();
                parcel2.writeNoException();
                return true;
            case 24:
                if (i != 1) {
                    return false;
                }
                int i2 = parcel.readInt();
                qz2.b(parcel);
                ((x) this).c.onCameraMoveStarted(i2);
                parcel2.writeNoException();
                return true;
            case 25:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder6 = parcel.readStrongBinder();
                if (strongBinder6 != null) {
                    IInterface iInterfaceQueryLocalInterface6 = strongBinder6.queryLocalInterface("com.google.android.gms.maps.model.internal.ICircleDelegate");
                    sg3Var = iInterfaceQueryLocalInterface6 instanceof ai3 ? (ai3) iInterfaceQueryLocalInterface6 : new sg3(strongBinder6, "com.google.android.gms.maps.model.internal.ICircleDelegate", (byte) 3);
                }
                qz2.b(parcel);
                ((p) this).c.onCircleClick(new Circle(sg3Var));
                parcel2.writeNoException();
                return true;
            default:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder7 = parcel.readStrongBinder();
                if (strongBinder7 != null) {
                    IInterface iInterfaceQueryLocalInterface7 = strongBinder7.queryLocalInterface("com.google.android.gms.maps.model.internal.IGroundOverlayDelegate");
                    jm3Var = iInterfaceQueryLocalInterface7 instanceof tm3 ? (tm3) iInterfaceQueryLocalInterface7 : new jm3(strongBinder7, "com.google.android.gms.maps.model.internal.IGroundOverlayDelegate", (byte) 3);
                }
                qz2.b(parcel);
                ((o) this).c.onGroundOverlayClick(new GroundOverlay(jm3Var));
                parcel2.writeNoException();
                return true;
        }
    }
}
