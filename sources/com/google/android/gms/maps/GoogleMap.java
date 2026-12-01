package com.google.android.gms.maps;

import android.graphics.Bitmap;
import android.location.Location;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.view.View;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.Circle;
import com.google.android.gms.maps.model.CircleOptions;
import com.google.android.gms.maps.model.FeatureLayer;
import com.google.android.gms.maps.model.FeatureLayerOptions;
import com.google.android.gms.maps.model.GroundOverlay;
import com.google.android.gms.maps.model.GroundOverlayOptions;
import com.google.android.gms.maps.model.IndoorBuilding;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;
import com.google.android.gms.maps.model.MapCapabilities;
import com.google.android.gms.maps.model.MapStyleOptions;
import com.google.android.gms.maps.model.Marker;
import com.google.android.gms.maps.model.MarkerOptions;
import com.google.android.gms.maps.model.PointOfInterest;
import com.google.android.gms.maps.model.Polygon;
import com.google.android.gms.maps.model.PolygonOptions;
import com.google.android.gms.maps.model.Polyline;
import com.google.android.gms.maps.model.PolylineOptions;
import com.google.android.gms.maps.model.TileOverlay;
import com.google.android.gms.maps.model.TileOverlayOptions;
import defpackage.ai3;
import defpackage.ap2;
import defpackage.ay2;
import defpackage.b03;
import defpackage.bn3;
import defpackage.bq2;
import defpackage.dn2;
import defpackage.do2;
import defpackage.e03;
import defpackage.em3;
import defpackage.ep2;
import defpackage.fq2;
import defpackage.jm3;
import defpackage.jp2;
import defpackage.jq2;
import defpackage.m81;
import defpackage.mh3;
import defpackage.mp2;
import defpackage.on2;
import defpackage.pm3;
import defpackage.po2;
import defpackage.qf;
import defpackage.ql3;
import defpackage.qz2;
import defpackage.sg3;
import defpackage.sm2;
import defpackage.tm3;
import defpackage.ui2;
import defpackage.vl2;
import defpackage.wm2;
import defpackage.wn2;
import defpackage.wo2;
import defpackage.xm3;
import defpackage.y3;
import defpackage.yk3;
import defpackage.zb3;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GoogleMap {
    public static final String DEMO_MAP_ID = "demo_map_id";
    public static final int MAP_TYPE_HYBRID = 4;
    public static final int MAP_TYPE_NONE = 0;
    public static final int MAP_TYPE_NORMAL = 1;
    public static final int MAP_TYPE_SATELLITE = 2;
    public static final int MAP_TYPE_TERRAIN = 3;
    public final zb3 a;
    public MapCapabilities b;
    public final HashMap c = new HashMap();
    public final HashMap d = new HashMap();
    public UiSettings e;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface CancelableCallback {
        void onCancel();

        void onFinish();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface InfoWindowAdapter {
        View getInfoContents(Marker marker);

        View getInfoWindow(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public interface OnCameraChangeListener {
        void onCameraChange(CameraPosition cameraPosition);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCameraIdleListener {
        void onCameraIdle();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCameraMoveCanceledListener {
        void onCameraMoveCanceled();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCameraMoveListener {
        void onCameraMove();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCameraMoveStartedListener {
        public static final int REASON_API_ANIMATION = 2;
        public static final int REASON_DEVELOPER_ANIMATION = 3;
        public static final int REASON_GESTURE = 1;

        void onCameraMoveStarted(int i);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnCircleClickListener {
        void onCircleClick(Circle circle);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnGroundOverlayClickListener {
        void onGroundOverlayClick(GroundOverlay groundOverlay);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnIndoorStateChangeListener {
        void onIndoorBuildingFocused();

        void onIndoorLevelActivated(IndoorBuilding indoorBuilding);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnInfoWindowClickListener {
        void onInfoWindowClick(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnInfoWindowCloseListener {
        void onInfoWindowClose(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnInfoWindowLongClickListener {
        void onInfoWindowLongClick(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMapCapabilitiesChangedListener {
        void onMapCapabilitiesChanged(MapCapabilities mapCapabilities);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMapClickListener {
        void onMapClick(LatLng latLng);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMapLoadedCallback {
        void onMapLoaded();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMapLongClickListener {
        void onMapLongClick(LatLng latLng);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMarkerClickListener {
        boolean onMarkerClick(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMarkerDragListener {
        void onMarkerDrag(Marker marker);

        void onMarkerDragEnd(Marker marker);

        void onMarkerDragStart(Marker marker);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMyLocationButtonClickListener {
        boolean onMyLocationButtonClick();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public interface OnMyLocationChangeListener {
        void onMyLocationChange(Location location);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnMyLocationClickListener {
        void onMyLocationClick(Location location);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnPoiClickListener {
        void onPoiClick(PointOfInterest pointOfInterest);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnPolygonClickListener {
        void onPolygonClick(Polygon polygon);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnPolylineClickListener {
        void onPolylineClick(Polyline polyline);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface SnapshotReadyCallback {
        void onSnapshotReady(Bitmap bitmap);
    }

    public GoogleMap(zb3 zb3Var) {
        e03.g(zb3Var);
        this.a = zb3Var;
    }

    public final Circle addCircle(CircleOptions circleOptions) {
        ai3 sg3Var;
        try {
            e03.h(circleOptions, "CircleOptions must not be null.");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, circleOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 35);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = mh3.b;
            if (strongBinder == null) {
                sg3Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.ICircleDelegate");
                sg3Var = iInterfaceQueryLocalInterface instanceof ai3 ? (ai3) iInterfaceQueryLocalInterface : new sg3(strongBinder, "com.google.android.gms.maps.model.internal.ICircleDelegate", (byte) 3);
            }
            parcelH1.recycle();
            return new Circle(sg3Var);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final GroundOverlay addGroundOverlay(GroundOverlayOptions groundOverlayOptions) {
        tm3 jm3Var;
        try {
            e03.h(groundOverlayOptions, "GroundOverlayOptions must not be null.");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, groundOverlayOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 12);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = pm3.b;
            if (strongBinder == null) {
                jm3Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IGroundOverlayDelegate");
                jm3Var = iInterfaceQueryLocalInterface instanceof tm3 ? (tm3) iInterfaceQueryLocalInterface : new jm3(strongBinder, "com.google.android.gms.maps.model.internal.IGroundOverlayDelegate", (byte) 3);
            }
            parcelH1.recycle();
            if (jm3Var != null) {
                return new GroundOverlay(jm3Var);
            }
            return null;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final Marker addMarker(MarkerOptions markerOptions) {
        try {
            e03.h(markerOptions, "MarkerOptions must not be null.");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, markerOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 11);
            wn2 wn2VarK1 = on2.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            if (wn2VarK1 != null) {
                return markerOptions.zzb() == 1 ? new y3(wn2VarK1) : new Marker(wn2VarK1);
            }
            return null;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final void addOnMapCapabilitiesChangedListener(OnMapCapabilitiesChangedListener onMapCapabilitiesChangedListener) {
        try {
            u uVar = new u(onMapCapabilitiesChangedListener);
            this.c.put(onMapCapabilitiesChangedListener, uVar);
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, uVar);
            zb3Var.l1(parcelI1, 110);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final Polygon addPolygon(PolygonOptions polygonOptions) {
        ap2 po2Var;
        try {
            e03.h(polygonOptions, "PolygonOptions must not be null");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, polygonOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 10);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = wo2.b;
            if (strongBinder == null) {
                po2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IPolygonDelegate");
                po2Var = iInterfaceQueryLocalInterface instanceof ap2 ? (ap2) iInterfaceQueryLocalInterface : new po2(strongBinder, "com.google.android.gms.maps.model.internal.IPolygonDelegate", (byte) 3);
            }
            parcelH1.recycle();
            return new Polygon(po2Var);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final Polyline addPolyline(PolylineOptions polylineOptions) {
        mp2 ep2Var;
        try {
            e03.h(polylineOptions, "PolylineOptions must not be null");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, polylineOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 9);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = jp2.b;
            if (strongBinder == null) {
                ep2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IPolylineDelegate");
                ep2Var = iInterfaceQueryLocalInterface instanceof mp2 ? (mp2) iInterfaceQueryLocalInterface : new ep2(strongBinder, "com.google.android.gms.maps.model.internal.IPolylineDelegate", (byte) 3);
            }
            parcelH1.recycle();
            return new Polyline(ep2Var);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final TileOverlay addTileOverlay(TileOverlayOptions tileOverlayOptions) {
        jq2 bq2Var;
        try {
            e03.h(tileOverlayOptions, "TileOverlayOptions must not be null.");
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, tileOverlayOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 13);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = fq2.b;
            if (strongBinder == null) {
                bq2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.ITileOverlayDelegate");
                bq2Var = iInterfaceQueryLocalInterface instanceof jq2 ? (jq2) iInterfaceQueryLocalInterface : new bq2(strongBinder, "com.google.android.gms.maps.model.internal.ITileOverlayDelegate", (byte) 3);
            }
            parcelH1.recycle();
            if (bq2Var != null) {
                return new TileOverlay(bq2Var);
            }
            return null;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final void animateCamera(CameraUpdate cameraUpdate, int i, CancelableCallback cancelableCallback) {
        try {
            e03.h(cameraUpdate, "CameraUpdate must not be null.");
            zb3 zb3Var = this.a;
            IObjectWrapper iObjectWrapperZza = cameraUpdate.zza();
            c cVar = cancelableCallback == null ? null : new c(cancelableCallback);
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, iObjectWrapperZza);
            parcelI1.writeInt(i);
            qz2.d(parcelI1, cVar);
            zb3Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void clear() {
        try {
            zb3 zb3Var = this.a;
            zb3Var.l1(zb3Var.i1(), 14);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final CameraPosition getCameraPosition() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 1);
            CameraPosition cameraPosition = (CameraPosition) qz2.a(parcelH1, CameraPosition.CREATOR);
            parcelH1.recycle();
            return cameraPosition;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public FeatureLayer getFeatureLayer(FeatureLayerOptions featureLayerOptions) {
        em3 yk3Var;
        String featureType = featureLayerOptions.getFeatureType();
        String datasetId = featureLayerOptions.getDatasetId();
        boolean zEquals = featureType.equals("DATASET");
        HashMap map = this.d;
        FeatureLayer featureLayer = zEquals ? (FeatureLayer) map.get(datasetId) : (FeatureLayer) map.get(featureType);
        if (featureLayer == null) {
            featureLayer = null;
            try {
                zb3 zb3Var = this.a;
                Parcel parcelI1 = zb3Var.i1();
                qz2.c(parcelI1, featureLayerOptions);
                Parcel parcelH1 = zb3Var.h1(parcelI1, 112);
                IBinder strongBinder = parcelH1.readStrongBinder();
                int i = ql3.b;
                if (strongBinder == null) {
                    yk3Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IFeatureLayerDelegate");
                    yk3Var = iInterfaceQueryLocalInterface instanceof em3 ? (em3) iInterfaceQueryLocalInterface : new yk3(strongBinder, "com.google.android.gms.maps.model.internal.IFeatureLayerDelegate", (byte) 3);
                }
                parcelH1.recycle();
                FeatureLayer featureLayer2 = new FeatureLayer(yk3Var);
                if (zEquals) {
                    map.put(datasetId, featureLayer2);
                    return featureLayer2;
                }
                map.put(featureType, featureLayer2);
                return featureLayer2;
            } catch (RemoteException e) {
                ui2.g(e);
            }
        }
        return featureLayer;
    }

    public IndoorBuilding getFocusedBuilding() {
        vl2 xm3Var;
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 44);
            IBinder strongBinder = parcelH1.readStrongBinder();
            int i = bn3.b;
            if (strongBinder == null) {
                xm3Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IIndoorBuildingDelegate");
                xm3Var = iInterfaceQueryLocalInterface instanceof vl2 ? (vl2) iInterfaceQueryLocalInterface : new xm3(strongBinder, "com.google.android.gms.maps.model.internal.IIndoorBuildingDelegate", (byte) 3);
            }
            parcelH1.recycle();
            if (xm3Var != null) {
                return new IndoorBuilding(xm3Var);
            }
            return null;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public MapCapabilities getMapCapabilities() {
        dn2 sm2Var;
        MapCapabilities mapCapabilities = this.b;
        if (mapCapabilities == null) {
            mapCapabilities = null;
            try {
                zb3 zb3Var = this.a;
                Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 109);
                IBinder strongBinder = parcelH1.readStrongBinder();
                int i = wm2.b;
                if (strongBinder == null) {
                    sm2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IMapCapabilitiesDelegate");
                    sm2Var = iInterfaceQueryLocalInterface instanceof dn2 ? (dn2) iInterfaceQueryLocalInterface : new sm2(strongBinder, "com.google.android.gms.maps.model.internal.IMapCapabilitiesDelegate", (byte) 3);
                }
                parcelH1.recycle();
                MapCapabilities mapCapabilities2 = new MapCapabilities(sm2Var);
                this.b = mapCapabilities2;
                return mapCapabilities2;
            } catch (RemoteException e) {
                ui2.g(e);
            }
        }
        return mapCapabilities;
    }

    public int getMapColorScheme() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 114);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public final int getMapType() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 15);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public final float getMaxZoomLevel() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 2);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public final float getMinZoomLevel() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 3);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    @Deprecated
    public final Location getMyLocation() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 23);
            Location location = (Location) qz2.a(parcelH1, Location.CREATOR);
            parcelH1.recycle();
            return location;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final Projection getProjection() {
        ay2 ay2Var;
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 26);
            IBinder strongBinder = parcelH1.readStrongBinder();
            if (strongBinder == null) {
                ay2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.internal.IProjectionDelegate");
                ay2Var = iInterfaceQueryLocalInterface instanceof ay2 ? (ay2) iInterfaceQueryLocalInterface : new ay2(strongBinder, "com.google.android.gms.maps.internal.IProjectionDelegate", (byte) 3);
            }
            parcelH1.recycle();
            return new Projection(ay2Var);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final UiSettings getUiSettings() {
        b03 b03Var;
        try {
            UiSettings uiSettings = this.e;
            if (uiSettings != null) {
                return uiSettings;
            }
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 25);
            IBinder strongBinder = parcelH1.readStrongBinder();
            if (strongBinder == null) {
                b03Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.internal.IUiSettingsDelegate");
                b03Var = iInterfaceQueryLocalInterface instanceof b03 ? (b03) iInterfaceQueryLocalInterface : new b03(strongBinder, "com.google.android.gms.maps.internal.IUiSettingsDelegate", (byte) 3);
            }
            parcelH1.recycle();
            UiSettings uiSettings2 = new UiSettings(b03Var);
            this.e = uiSettings2;
            return uiSettings2;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final boolean isBuildingsEnabled() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 40);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final boolean isIndoorEnabled() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 19);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final boolean isMyLocationEnabled() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 21);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final boolean isTrafficEnabled() {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelH1 = zb3Var.h1(zb3Var.i1(), 17);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final void moveCamera(CameraUpdate cameraUpdate) {
        try {
            e03.h(cameraUpdate, "CameraUpdate must not be null.");
            zb3 zb3Var = this.a;
            IObjectWrapper iObjectWrapperZza = cameraUpdate.zza();
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, iObjectWrapperZza);
            zb3Var.l1(parcelI1, 4);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void removeOnMapCapabilitiesChangedListener(OnMapCapabilitiesChangedListener onMapCapabilitiesChangedListener) {
        try {
            HashMap map = this.c;
            if (map.containsKey(onMapCapabilitiesChangedListener)) {
                zb3 zb3Var = this.a;
                do2 do2Var = (do2) map.get(onMapCapabilitiesChangedListener);
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, do2Var);
                zb3Var.l1(parcelI1, 111);
                map.remove(onMapCapabilitiesChangedListener);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void resetMinMaxZoomPreference() {
        try {
            zb3 zb3Var = this.a;
            zb3Var.l1(zb3Var.i1(), 94);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setBuildingsEnabled(boolean z) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            zb3Var.l1(parcelI1, 41);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setContentDescription(String str) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeString(str);
            zb3Var.l1(parcelI1, 61);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final boolean setIndoorEnabled(boolean z) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 20);
            boolean z2 = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z2;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final void setInfoWindowAdapter(InfoWindowAdapter infoWindowAdapter) {
        zb3 zb3Var = this.a;
        try {
            if (infoWindowAdapter == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 33);
            } else {
                h hVar = new h(infoWindowAdapter);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, hVar);
                zb3Var.l1(parcelI2, 33);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setLatLngBoundsForCameraTarget(LatLngBounds latLngBounds) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, latLngBounds);
            zb3Var.l1(parcelI1, 95);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setLocationSource(LocationSource locationSource) {
        zb3 zb3Var = this.a;
        try {
            if (locationSource == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 24);
            } else {
                v vVar = new v(locationSource);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, vVar);
                zb3Var.l1(parcelI2, 24);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setMapColorScheme(int i) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeInt(i);
            zb3Var.l1(parcelI1, 113);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public boolean setMapStyle(MapStyleOptions mapStyleOptions) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            qz2.c(parcelI1, mapStyleOptions);
            Parcel parcelH1 = zb3Var.h1(parcelI1, 91);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final void setMapType(int i) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeInt(i);
            zb3Var.l1(parcelI1, 16);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setMaxZoomPreference(float f) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeFloat(f);
            zb3Var.l1(parcelI1, 93);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setMinZoomPreference(float f) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeFloat(f);
            zb3Var.l1(parcelI1, 92);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setMyLocationEnabled(boolean z) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            zb3Var.l1(parcelI1, 22);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    @Deprecated
    public final void setOnCameraChangeListener(OnCameraChangeListener onCameraChangeListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCameraChangeListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 27);
            } else {
                w wVar = new w(onCameraChangeListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, wVar);
                zb3Var.l1(parcelI2, 27);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnCameraIdleListener(OnCameraIdleListener onCameraIdleListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCameraIdleListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 99);
            } else {
                a0 a0Var = new a0(onCameraIdleListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, a0Var);
                zb3Var.l1(parcelI2, 99);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnCameraMoveCanceledListener(OnCameraMoveCanceledListener onCameraMoveCanceledListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCameraMoveCanceledListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 98);
            } else {
                z zVar = new z(onCameraMoveCanceledListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, zVar);
                zb3Var.l1(parcelI2, 98);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnCameraMoveListener(OnCameraMoveListener onCameraMoveListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCameraMoveListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 97);
            } else {
                y yVar = new y(onCameraMoveListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, yVar);
                zb3Var.l1(parcelI2, 97);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnCameraMoveStartedListener(OnCameraMoveStartedListener onCameraMoveStartedListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCameraMoveStartedListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 96);
            } else {
                x xVar = new x(onCameraMoveStartedListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, xVar);
                zb3Var.l1(parcelI2, 96);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnCircleClickListener(OnCircleClickListener onCircleClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onCircleClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 89);
            } else {
                p pVar = new p(onCircleClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, pVar);
                zb3Var.l1(parcelI2, 89);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnGroundOverlayClickListener(OnGroundOverlayClickListener onGroundOverlayClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onGroundOverlayClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 83);
            } else {
                o oVar = new o(onGroundOverlayClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, oVar);
                zb3Var.l1(parcelI2, 83);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnIndoorStateChangeListener(OnIndoorStateChangeListener onIndoorStateChangeListener) {
        zb3 zb3Var = this.a;
        try {
            if (onIndoorStateChangeListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 45);
            } else {
                m mVar = new m(onIndoorStateChangeListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, mVar);
                zb3Var.l1(parcelI2, 45);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnInfoWindowClickListener(OnInfoWindowClickListener onInfoWindowClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onInfoWindowClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 32);
            } else {
                e eVar = new e(onInfoWindowClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, eVar);
                zb3Var.l1(parcelI2, 32);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnInfoWindowCloseListener(OnInfoWindowCloseListener onInfoWindowCloseListener) {
        zb3 zb3Var = this.a;
        try {
            if (onInfoWindowCloseListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 86);
            } else {
                g gVar = new g(onInfoWindowCloseListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, gVar);
                zb3Var.l1(parcelI2, 86);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnInfoWindowLongClickListener(OnInfoWindowLongClickListener onInfoWindowLongClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onInfoWindowLongClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 84);
            } else {
                f fVar = new f(onInfoWindowLongClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, fVar);
                zb3Var.l1(parcelI2, 84);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMapClickListener(OnMapClickListener onMapClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMapClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 28);
            } else {
                b0 b0Var = new b0(onMapClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, b0Var);
                zb3Var.l1(parcelI2, 28);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setOnMapLoadedCallback(OnMapLoadedCallback onMapLoadedCallback) {
        zb3 zb3Var = this.a;
        try {
            if (onMapLoadedCallback == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 42);
            } else {
                l lVar = new l(onMapLoadedCallback);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, lVar);
                zb3Var.l1(parcelI2, 42);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMapLongClickListener(OnMapLongClickListener onMapLongClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMapLongClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 29);
            } else {
                b bVar = new b(onMapLongClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, bVar);
                zb3Var.l1(parcelI2, 29);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMarkerClickListener(OnMarkerClickListener onMarkerClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMarkerClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 30);
            } else {
                a aVar = new a(onMarkerClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, aVar);
                zb3Var.l1(parcelI2, 30);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMarkerDragListener(OnMarkerDragListener onMarkerDragListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMarkerDragListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 31);
            } else {
                d dVar = new d(onMarkerDragListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, dVar);
                zb3Var.l1(parcelI2, 31);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMyLocationButtonClickListener(OnMyLocationButtonClickListener onMyLocationButtonClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMyLocationButtonClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 37);
            } else {
                j jVar = new j(onMyLocationButtonClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, jVar);
                zb3Var.l1(parcelI2, 37);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    @Deprecated
    public final void setOnMyLocationChangeListener(OnMyLocationChangeListener onMyLocationChangeListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMyLocationChangeListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 36);
            } else {
                i iVar = new i(onMyLocationChangeListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, iVar);
                zb3Var.l1(parcelI2, 36);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnMyLocationClickListener(OnMyLocationClickListener onMyLocationClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onMyLocationClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 107);
            } else {
                k kVar = new k(onMyLocationClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, kVar);
                zb3Var.l1(parcelI2, 107);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnPoiClickListener(OnPoiClickListener onPoiClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onPoiClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 80);
            } else {
                t tVar = new t(onPoiClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, tVar);
                zb3Var.l1(parcelI2, 80);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnPolygonClickListener(OnPolygonClickListener onPolygonClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onPolygonClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 85);
            } else {
                q qVar = new q(onPolygonClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, qVar);
                zb3Var.l1(parcelI2, 85);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setOnPolylineClickListener(OnPolylineClickListener onPolylineClickListener) {
        zb3 zb3Var = this.a;
        try {
            if (onPolylineClickListener == null) {
                Parcel parcelI1 = zb3Var.i1();
                qz2.d(parcelI1, null);
                zb3Var.l1(parcelI1, 87);
            } else {
                r rVar = new r(onPolylineClickListener);
                Parcel parcelI2 = zb3Var.i1();
                qz2.d(parcelI2, rVar);
                zb3Var.l1(parcelI2, 87);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setPadding(int i, int i2, int i3, int i4) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            parcelI1.writeInt(i);
            parcelI1.writeInt(i2);
            parcelI1.writeInt(i3);
            parcelI1.writeInt(i4);
            zb3Var.l1(parcelI1, 39);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void setTrafficEnabled(boolean z) {
        try {
            zb3 zb3Var = this.a;
            Parcel parcelI1 = zb3Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            zb3Var.l1(parcelI1, 18);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void snapshot(SnapshotReadyCallback snapshotReadyCallback, Bitmap bitmap) {
        e03.h(snapshotReadyCallback, "Callback must not be null.");
        m81 m81Var = bitmap != null ? new m81(bitmap) : null;
        try {
            zb3 zb3Var = this.a;
            s sVar = new s(snapshotReadyCallback);
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, sVar);
            qz2.d(parcelI1, m81Var);
            zb3Var.l1(parcelI1, 38);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void stopAnimation() {
        try {
            zb3 zb3Var = this.a;
            zb3Var.l1(zb3Var.i1(), 8);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void snapshot(SnapshotReadyCallback snapshotReadyCallback) {
        e03.h(snapshotReadyCallback, "Callback must not be null.");
        snapshot(snapshotReadyCallback, null);
    }

    public final void animateCamera(CameraUpdate cameraUpdate) {
        try {
            e03.h(cameraUpdate, "CameraUpdate must not be null.");
            zb3 zb3Var = this.a;
            IObjectWrapper iObjectWrapperZza = cameraUpdate.zza();
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, iObjectWrapperZza);
            zb3Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public final void animateCamera(CameraUpdate cameraUpdate, CancelableCallback cancelableCallback) {
        try {
            e03.h(cameraUpdate, "CameraUpdate must not be null.");
            zb3 zb3Var = this.a;
            IObjectWrapper iObjectWrapperZza = cameraUpdate.zza();
            c cVar = cancelableCallback == null ? null : new c(cancelableCallback);
            Parcel parcelI1 = zb3Var.i1();
            qz2.d(parcelI1, iObjectWrapperZza);
            qz2.d(parcelI1, cVar);
            zb3Var.l1(parcelI1, 6);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
