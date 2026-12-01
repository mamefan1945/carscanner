package com.google.android.gms.maps;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Color;
import android.os.Parcel;
import android.os.Parcelable;
import android.util.AttributeSet;
import com.google.android.gms.common.internal.ReflectedParcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;
import defpackage.aj2;
import defpackage.ci1;
import defpackage.g9;
import defpackage.p11;
import defpackage.qf;
import defpackage.qh;
import defpackage.uy1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class GoogleMapOptions extends AbstractSafeParcelable implements ReflectedParcelable {
    public static final Parcelable.Creator<GoogleMapOptions> CREATOR = new qh((byte) 24);
    public static final Integer u = Integer.valueOf(Color.argb(p11.ACTION_MASK, 236, 233, 225));
    public Boolean a;
    public Boolean b;
    public int c;
    public CameraPosition d;
    public Boolean e;
    public Boolean f;
    public Boolean g;
    public Boolean h;
    public Boolean i;
    public Boolean j;
    public Boolean k;
    public Boolean l;
    public Boolean m;
    public Float n;
    public Float o;
    public LatLngBounds p;
    public Boolean q;
    public Integer r;
    public String s;
    public int t;

    public GoogleMapOptions(byte b, byte b2, int i, CameraPosition cameraPosition, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11, Float f, Float f2, LatLngBounds latLngBounds, byte b12, Integer num, String str, int i2) {
        this.c = -1;
        this.n = null;
        this.o = null;
        this.p = null;
        this.r = null;
        this.s = null;
        this.a = uy1.q(b);
        this.b = uy1.q(b2);
        this.c = i;
        this.d = cameraPosition;
        this.e = uy1.q(b3);
        this.f = uy1.q(b4);
        this.g = uy1.q(b5);
        this.h = uy1.q(b6);
        this.i = uy1.q(b7);
        this.j = uy1.q(b8);
        this.k = uy1.q(b9);
        this.l = uy1.q(b10);
        this.m = uy1.q(b11);
        this.n = f;
        this.o = f2;
        this.p = latLngBounds;
        this.q = uy1.q(b12);
        this.r = num;
        this.s = str;
        this.t = i2;
    }

    public static GoogleMapOptions createFromAttributes(Context context, AttributeSet attributeSet) {
        String string;
        if (context == null || attributeSet == null) {
            return null;
        }
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, ci1.MapAttrs);
        GoogleMapOptions googleMapOptions = new GoogleMapOptions();
        int i = ci1.MapAttrs_mapType;
        if (typedArrayObtainAttributes.hasValue(i)) {
            googleMapOptions.mapType(typedArrayObtainAttributes.getInt(i, -1));
        }
        int i2 = ci1.MapAttrs_zOrderOnTop;
        if (typedArrayObtainAttributes.hasValue(i2)) {
            googleMapOptions.zOrderOnTop(typedArrayObtainAttributes.getBoolean(i2, false));
        }
        int i3 = ci1.MapAttrs_useViewLifecycle;
        if (typedArrayObtainAttributes.hasValue(i3)) {
            googleMapOptions.useViewLifecycleInFragment(typedArrayObtainAttributes.getBoolean(i3, false));
        }
        int i4 = ci1.MapAttrs_uiCompass;
        if (typedArrayObtainAttributes.hasValue(i4)) {
            googleMapOptions.compassEnabled(typedArrayObtainAttributes.getBoolean(i4, true));
        }
        int i5 = ci1.MapAttrs_uiRotateGestures;
        if (typedArrayObtainAttributes.hasValue(i5)) {
            googleMapOptions.rotateGesturesEnabled(typedArrayObtainAttributes.getBoolean(i5, true));
        }
        int i6 = ci1.MapAttrs_uiScrollGesturesDuringRotateOrZoom;
        if (typedArrayObtainAttributes.hasValue(i6)) {
            googleMapOptions.scrollGesturesEnabledDuringRotateOrZoom(typedArrayObtainAttributes.getBoolean(i6, true));
        }
        int i7 = ci1.MapAttrs_uiScrollGestures;
        if (typedArrayObtainAttributes.hasValue(i7)) {
            googleMapOptions.scrollGesturesEnabled(typedArrayObtainAttributes.getBoolean(i7, true));
        }
        int i8 = ci1.MapAttrs_uiTiltGestures;
        if (typedArrayObtainAttributes.hasValue(i8)) {
            googleMapOptions.tiltGesturesEnabled(typedArrayObtainAttributes.getBoolean(i8, true));
        }
        int i9 = ci1.MapAttrs_uiZoomGestures;
        if (typedArrayObtainAttributes.hasValue(i9)) {
            googleMapOptions.zoomGesturesEnabled(typedArrayObtainAttributes.getBoolean(i9, true));
        }
        int i10 = ci1.MapAttrs_uiZoomControls;
        if (typedArrayObtainAttributes.hasValue(i10)) {
            googleMapOptions.zoomControlsEnabled(typedArrayObtainAttributes.getBoolean(i10, true));
        }
        int i11 = ci1.MapAttrs_liteMode;
        if (typedArrayObtainAttributes.hasValue(i11)) {
            googleMapOptions.liteMode(typedArrayObtainAttributes.getBoolean(i11, false));
        }
        int i12 = ci1.MapAttrs_uiMapToolbar;
        if (typedArrayObtainAttributes.hasValue(i12)) {
            googleMapOptions.mapToolbarEnabled(typedArrayObtainAttributes.getBoolean(i12, true));
        }
        int i13 = ci1.MapAttrs_ambientEnabled;
        if (typedArrayObtainAttributes.hasValue(i13)) {
            googleMapOptions.ambientEnabled(typedArrayObtainAttributes.getBoolean(i13, false));
        }
        int i14 = ci1.MapAttrs_cameraMinZoomPreference;
        if (typedArrayObtainAttributes.hasValue(i14)) {
            googleMapOptions.minZoomPreference(typedArrayObtainAttributes.getFloat(i14, Float.NEGATIVE_INFINITY));
        }
        if (typedArrayObtainAttributes.hasValue(i14)) {
            googleMapOptions.maxZoomPreference(typedArrayObtainAttributes.getFloat(ci1.MapAttrs_cameraMaxZoomPreference, Float.POSITIVE_INFINITY));
        }
        int i15 = ci1.MapAttrs_backgroundColor;
        if (typedArrayObtainAttributes.hasValue(i15)) {
            googleMapOptions.backgroundColor(Integer.valueOf(typedArrayObtainAttributes.getColor(i15, u.intValue())));
        }
        int i16 = ci1.MapAttrs_mapId;
        if (typedArrayObtainAttributes.hasValue(i16) && (string = typedArrayObtainAttributes.getString(i16)) != null && !string.isEmpty()) {
            googleMapOptions.mapId(string);
        }
        int i17 = ci1.MapAttrs_mapColorScheme;
        if (typedArrayObtainAttributes.hasValue(i17)) {
            googleMapOptions.mapColorScheme(typedArrayObtainAttributes.getInt(i17, 0));
        }
        googleMapOptions.latLngBoundsForCameraTarget(zzb(context, attributeSet));
        googleMapOptions.camera(zza(context, attributeSet));
        typedArrayObtainAttributes.recycle();
        return googleMapOptions;
    }

    public static CameraPosition zza(Context context, AttributeSet attributeSet) {
        if (context == null || attributeSet == null) {
            return null;
        }
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, ci1.MapAttrs);
        int i = ci1.MapAttrs_cameraTargetLat;
        float f = typedArrayObtainAttributes.hasValue(i) ? typedArrayObtainAttributes.getFloat(i, qf.HUE_RED) : 0.0f;
        int i2 = ci1.MapAttrs_cameraTargetLng;
        LatLng latLng = new LatLng(f, typedArrayObtainAttributes.hasValue(i2) ? typedArrayObtainAttributes.getFloat(i2, qf.HUE_RED) : 0.0f);
        CameraPosition.Builder builder = CameraPosition.builder();
        builder.target(latLng);
        int i3 = ci1.MapAttrs_cameraZoom;
        if (typedArrayObtainAttributes.hasValue(i3)) {
            builder.zoom(typedArrayObtainAttributes.getFloat(i3, qf.HUE_RED));
        }
        int i4 = ci1.MapAttrs_cameraBearing;
        if (typedArrayObtainAttributes.hasValue(i4)) {
            builder.bearing(typedArrayObtainAttributes.getFloat(i4, qf.HUE_RED));
        }
        int i5 = ci1.MapAttrs_cameraTilt;
        if (typedArrayObtainAttributes.hasValue(i5)) {
            builder.tilt(typedArrayObtainAttributes.getFloat(i5, qf.HUE_RED));
        }
        typedArrayObtainAttributes.recycle();
        return builder.build();
    }

    public static LatLngBounds zzb(Context context, AttributeSet attributeSet) {
        if (context == null || attributeSet == null) {
            return null;
        }
        TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, ci1.MapAttrs);
        int i = ci1.MapAttrs_latLngBoundsSouthWestLatitude;
        Float fValueOf = typedArrayObtainAttributes.hasValue(i) ? Float.valueOf(typedArrayObtainAttributes.getFloat(i, qf.HUE_RED)) : null;
        int i2 = ci1.MapAttrs_latLngBoundsSouthWestLongitude;
        Float fValueOf2 = typedArrayObtainAttributes.hasValue(i2) ? Float.valueOf(typedArrayObtainAttributes.getFloat(i2, qf.HUE_RED)) : null;
        int i3 = ci1.MapAttrs_latLngBoundsNorthEastLatitude;
        Float fValueOf3 = typedArrayObtainAttributes.hasValue(i3) ? Float.valueOf(typedArrayObtainAttributes.getFloat(i3, qf.HUE_RED)) : null;
        int i4 = ci1.MapAttrs_latLngBoundsNorthEastLongitude;
        Float fValueOf4 = typedArrayObtainAttributes.hasValue(i4) ? Float.valueOf(typedArrayObtainAttributes.getFloat(i4, qf.HUE_RED)) : null;
        typedArrayObtainAttributes.recycle();
        if (fValueOf == null || fValueOf2 == null || fValueOf3 == null || fValueOf4 == null) {
            return null;
        }
        return new LatLngBounds(new LatLng(fValueOf.floatValue(), fValueOf2.floatValue()), new LatLng(fValueOf3.floatValue(), fValueOf4.floatValue()));
    }

    public GoogleMapOptions ambientEnabled(boolean z) {
        this.m = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions backgroundColor(Integer num) {
        this.r = num;
        return this;
    }

    public GoogleMapOptions camera(CameraPosition cameraPosition) {
        this.d = cameraPosition;
        return this;
    }

    public GoogleMapOptions compassEnabled(boolean z) {
        this.f = Boolean.valueOf(z);
        return this;
    }

    public Boolean getAmbientEnabled() {
        return this.m;
    }

    public Integer getBackgroundColor() {
        return this.r;
    }

    public CameraPosition getCamera() {
        return this.d;
    }

    public Boolean getCompassEnabled() {
        return this.f;
    }

    public LatLngBounds getLatLngBoundsForCameraTarget() {
        return this.p;
    }

    public Boolean getLiteMode() {
        return this.k;
    }

    public int getMapColorScheme() {
        return this.t;
    }

    public String getMapId() {
        return this.s;
    }

    public Boolean getMapToolbarEnabled() {
        return this.l;
    }

    public int getMapType() {
        return this.c;
    }

    public Float getMaxZoomPreference() {
        return this.o;
    }

    public Float getMinZoomPreference() {
        return this.n;
    }

    public Boolean getRotateGesturesEnabled() {
        return this.j;
    }

    public Boolean getScrollGesturesEnabled() {
        return this.g;
    }

    public Boolean getScrollGesturesEnabledDuringRotateOrZoom() {
        return this.q;
    }

    public Boolean getTiltGesturesEnabled() {
        return this.i;
    }

    public Boolean getUseViewLifecycleInFragment() {
        return this.b;
    }

    public Boolean getZOrderOnTop() {
        return this.a;
    }

    public Boolean getZoomControlsEnabled() {
        return this.e;
    }

    public Boolean getZoomGesturesEnabled() {
        return this.h;
    }

    public GoogleMapOptions latLngBoundsForCameraTarget(LatLngBounds latLngBounds) {
        this.p = latLngBounds;
        return this;
    }

    public GoogleMapOptions liteMode(boolean z) {
        this.k = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions mapColorScheme(int i) {
        this.t = i;
        return this;
    }

    public GoogleMapOptions mapId(String str) {
        this.s = str;
        return this;
    }

    public GoogleMapOptions mapToolbarEnabled(boolean z) {
        this.l = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions mapType(int i) {
        this.c = i;
        return this;
    }

    public GoogleMapOptions maxZoomPreference(float f) {
        this.o = Float.valueOf(f);
        return this;
    }

    public GoogleMapOptions minZoomPreference(float f) {
        this.n = Float.valueOf(f);
        return this;
    }

    public GoogleMapOptions rotateGesturesEnabled(boolean z) {
        this.j = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions scrollGesturesEnabled(boolean z) {
        this.g = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions scrollGesturesEnabledDuringRotateOrZoom(boolean z) {
        this.q = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions tiltGesturesEnabled(boolean z) {
        this.i = Boolean.valueOf(z);
        return this;
    }

    public final String toString() {
        g9 g9Var = new g9(this);
        g9Var.o(Integer.valueOf(this.c), "MapType");
        g9Var.o(this.k, "LiteMode");
        g9Var.o(this.d, "Camera");
        g9Var.o(this.f, "CompassEnabled");
        g9Var.o(this.e, "ZoomControlsEnabled");
        g9Var.o(this.g, "ScrollGesturesEnabled");
        g9Var.o(this.h, "ZoomGesturesEnabled");
        g9Var.o(this.i, "TiltGesturesEnabled");
        g9Var.o(this.j, "RotateGesturesEnabled");
        g9Var.o(this.q, "ScrollGesturesEnabledDuringRotateOrZoom");
        g9Var.o(this.l, "MapToolbarEnabled");
        g9Var.o(this.m, "AmbientEnabled");
        g9Var.o(this.n, "MinZoomPreference");
        g9Var.o(this.o, "MaxZoomPreference");
        g9Var.o(this.r, "BackgroundColor");
        g9Var.o(this.p, "LatLngBoundsForCameraTarget");
        g9Var.o(this.a, "ZOrderOnTop");
        g9Var.o(this.b, "UseViewLifecycleInFragment");
        g9Var.o(Integer.valueOf(this.t), "mapColorScheme");
        return g9Var.toString();
    }

    public GoogleMapOptions useViewLifecycleInFragment(boolean z) {
        this.b = Boolean.valueOf(z);
        return this;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        byte bM = uy1.m(this.a);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(bM);
        byte bM2 = uy1.m(this.b);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(bM2);
        int mapType = getMapType();
        aj2.x(parcel, 4, 4);
        parcel.writeInt(mapType);
        aj2.r(parcel, 5, getCamera(), i);
        byte bM3 = uy1.m(this.e);
        aj2.x(parcel, 6, 4);
        parcel.writeInt(bM3);
        byte bM4 = uy1.m(this.f);
        aj2.x(parcel, 7, 4);
        parcel.writeInt(bM4);
        byte bM5 = uy1.m(this.g);
        aj2.x(parcel, 8, 4);
        parcel.writeInt(bM5);
        byte bM6 = uy1.m(this.h);
        aj2.x(parcel, 9, 4);
        parcel.writeInt(bM6);
        byte bM7 = uy1.m(this.i);
        aj2.x(parcel, 10, 4);
        parcel.writeInt(bM7);
        byte bM8 = uy1.m(this.j);
        aj2.x(parcel, 11, 4);
        parcel.writeInt(bM8);
        byte bM9 = uy1.m(this.k);
        aj2.x(parcel, 12, 4);
        parcel.writeInt(bM9);
        byte bM10 = uy1.m(this.l);
        aj2.x(parcel, 14, 4);
        parcel.writeInt(bM10);
        byte bM11 = uy1.m(this.m);
        aj2.x(parcel, 15, 4);
        parcel.writeInt(bM11);
        aj2.o(parcel, 16, getMinZoomPreference());
        aj2.o(parcel, 17, getMaxZoomPreference());
        aj2.r(parcel, 18, getLatLngBoundsForCameraTarget(), i);
        byte bM12 = uy1.m(this.q);
        aj2.x(parcel, 19, 4);
        parcel.writeInt(bM12);
        aj2.q(parcel, 20, getBackgroundColor());
        aj2.s(parcel, 21, getMapId());
        int mapColorScheme = getMapColorScheme();
        aj2.x(parcel, 23, 4);
        parcel.writeInt(mapColorScheme);
        aj2.A(parcel, iZ);
    }

    public GoogleMapOptions zOrderOnTop(boolean z) {
        this.a = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions zoomControlsEnabled(boolean z) {
        this.e = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions zoomGesturesEnabled(boolean z) {
        this.h = Boolean.valueOf(z);
        return this;
    }

    public GoogleMapOptions() {
        this.c = -1;
        this.n = null;
        this.o = null;
        this.p = null;
        this.r = null;
        this.s = null;
    }
}
