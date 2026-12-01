package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import android.view.View;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.aj2;
import defpackage.eo2;
import defpackage.jj1;
import defpackage.m81;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MarkerOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<MarkerOptions> CREATOR = new eo2((byte) 25);
    public LatLng a;
    public String b;
    public String c;
    public BitmapDescriptor d;
    public float e;
    public float f;
    public boolean g;
    public boolean h;
    public boolean i;
    public float j;
    public float k;
    public float l;
    public float m;
    public float n;
    public int o;
    public View p;
    public int q;
    public String r;
    public final float s;

    public MarkerOptions(LatLng latLng, String str, String str2, IBinder iBinder, float f, float f2, boolean z, boolean z2, boolean z3, float f3, float f4, float f5, float f6, float f7, int i, IBinder iBinder2, int i2, String str3, float f8) {
        this.e = 0.5f;
        this.f = 1.0f;
        this.h = true;
        this.i = false;
        this.j = qf.HUE_RED;
        this.k = 0.5f;
        this.l = qf.HUE_RED;
        this.m = 1.0f;
        this.o = 0;
        this.a = latLng;
        this.b = str;
        this.c = str2;
        if (iBinder == null) {
            this.d = null;
        } else {
            this.d = new BitmapDescriptor(m81.k1(iBinder));
        }
        this.e = f;
        this.f = f2;
        this.g = z;
        this.h = z2;
        this.i = z3;
        this.j = f3;
        this.k = f4;
        this.l = f5;
        this.m = f6;
        this.n = f7;
        this.q = i2;
        this.o = i;
        IObjectWrapper iObjectWrapperK1 = m81.k1(iBinder2);
        this.p = iObjectWrapperK1 != null ? (View) m81.l1(iObjectWrapperK1) : null;
        this.r = str3;
        this.s = f8;
    }

    public MarkerOptions alpha(float f) {
        this.m = f;
        return this;
    }

    public MarkerOptions anchor(float f, float f2) {
        this.e = f;
        this.f = f2;
        return this;
    }

    public MarkerOptions contentDescription(String str) {
        this.r = str;
        return this;
    }

    public MarkerOptions draggable(boolean z) {
        this.g = z;
        return this;
    }

    public MarkerOptions flat(boolean z) {
        this.i = z;
        return this;
    }

    public float getAlpha() {
        return this.m;
    }

    public float getAnchorU() {
        return this.e;
    }

    public float getAnchorV() {
        return this.f;
    }

    public BitmapDescriptor getIcon() {
        return this.d;
    }

    public float getInfoWindowAnchorU() {
        return this.k;
    }

    public float getInfoWindowAnchorV() {
        return this.l;
    }

    public LatLng getPosition() {
        return this.a;
    }

    public float getRotation() {
        return this.j;
    }

    public String getSnippet() {
        return this.c;
    }

    public String getTitle() {
        return this.b;
    }

    public float getZIndex() {
        return this.n;
    }

    public MarkerOptions icon(BitmapDescriptor bitmapDescriptor) {
        this.d = bitmapDescriptor;
        return this;
    }

    public MarkerOptions infoWindowAnchor(float f, float f2) {
        this.k = f;
        this.l = f2;
        return this;
    }

    public boolean isDraggable() {
        return this.g;
    }

    public boolean isFlat() {
        return this.i;
    }

    public boolean isVisible() {
        return this.h;
    }

    public MarkerOptions position(LatLng latLng) {
        if (latLng != null) {
            this.a = latLng;
            return this;
        }
        jj1.h("latlng cannot be null - a position is required.");
        return null;
    }

    public MarkerOptions rotation(float f) {
        this.j = f;
        return this;
    }

    public MarkerOptions snippet(String str) {
        this.c = str;
        return this;
    }

    public MarkerOptions title(String str) {
        this.b = str;
        return this;
    }

    public MarkerOptions visible(boolean z) {
        this.h = z;
        return this;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 2, getPosition(), i);
        aj2.s(parcel, 3, getTitle());
        aj2.s(parcel, 4, getSnippet());
        BitmapDescriptor bitmapDescriptor = this.d;
        aj2.p(parcel, 5, bitmapDescriptor == null ? null : bitmapDescriptor.zza().asBinder());
        float anchorU = getAnchorU();
        aj2.x(parcel, 6, 4);
        parcel.writeFloat(anchorU);
        float anchorV = getAnchorV();
        aj2.x(parcel, 7, 4);
        parcel.writeFloat(anchorV);
        boolean zIsDraggable = isDraggable();
        aj2.x(parcel, 8, 4);
        parcel.writeInt(zIsDraggable ? 1 : 0);
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 9, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        boolean zIsFlat = isFlat();
        aj2.x(parcel, 10, 4);
        parcel.writeInt(zIsFlat ? 1 : 0);
        float rotation = getRotation();
        aj2.x(parcel, 11, 4);
        parcel.writeFloat(rotation);
        float infoWindowAnchorU = getInfoWindowAnchorU();
        aj2.x(parcel, 12, 4);
        parcel.writeFloat(infoWindowAnchorU);
        float infoWindowAnchorV = getInfoWindowAnchorV();
        aj2.x(parcel, 13, 4);
        parcel.writeFloat(infoWindowAnchorV);
        float alpha = getAlpha();
        aj2.x(parcel, 14, 4);
        parcel.writeFloat(alpha);
        float zIndex = getZIndex();
        aj2.x(parcel, 15, 4);
        parcel.writeFloat(zIndex);
        int i2 = this.o;
        aj2.x(parcel, 17, 4);
        parcel.writeInt(i2);
        aj2.p(parcel, 18, new m81(this.p));
        int i3 = this.q;
        aj2.x(parcel, 19, 4);
        parcel.writeInt(i3);
        aj2.s(parcel, 20, this.r);
        aj2.x(parcel, 21, 4);
        parcel.writeFloat(this.s);
        aj2.A(parcel, iZ);
    }

    public MarkerOptions zIndex(float f) {
        this.n = f;
        return this;
    }

    public final int zza() {
        return this.o;
    }

    public final int zzb() {
        return this.q;
    }

    public final View zzc() {
        return this.p;
    }

    public final MarkerOptions zzd(int i) {
        this.o = i;
        return this;
    }

    public final MarkerOptions zze(View view) {
        this.p = view;
        return this;
    }

    public final MarkerOptions zzf(int i) {
        this.q = 1;
        return this;
    }

    public MarkerOptions() {
        this.e = 0.5f;
        this.f = 1.0f;
        this.h = true;
        this.i = false;
        this.j = qf.HUE_RED;
        this.k = 0.5f;
        this.l = qf.HUE_RED;
        this.m = 1.0f;
        this.o = 0;
    }
}
