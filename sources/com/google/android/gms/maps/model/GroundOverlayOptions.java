package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.m81;
import defpackage.qf;
import defpackage.ro2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class GroundOverlayOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<GroundOverlayOptions> CREATOR = new ro2((byte) 19);
    public static final float NO_DIMENSION = -1.0f;
    public BitmapDescriptor a;
    public LatLng b;
    public float c;
    public float d;
    public LatLngBounds e;
    public float f;
    public float g;
    public boolean h;
    public float i;
    public float j;
    public float k;
    public boolean l;

    public GroundOverlayOptions(IBinder iBinder, LatLng latLng, float f, float f2, LatLngBounds latLngBounds, float f3, float f4, boolean z, float f5, float f6, float f7, boolean z2) {
        this.h = true;
        this.i = qf.HUE_RED;
        this.j = 0.5f;
        this.k = 0.5f;
        this.l = false;
        this.a = new BitmapDescriptor(m81.k1(iBinder));
        this.b = latLng;
        this.c = f;
        this.d = f2;
        this.e = latLngBounds;
        this.f = f3;
        this.g = f4;
        this.h = z;
        this.i = f5;
        this.j = f6;
        this.k = f7;
        this.l = z2;
    }

    public GroundOverlayOptions anchor(float f, float f2) {
        this.j = f;
        this.k = f2;
        return this;
    }

    public GroundOverlayOptions bearing(float f) {
        this.f = ((f % 360.0f) + 360.0f) % 360.0f;
        return this;
    }

    public GroundOverlayOptions clickable(boolean z) {
        this.l = z;
        return this;
    }

    public float getAnchorU() {
        return this.j;
    }

    public float getAnchorV() {
        return this.k;
    }

    public float getBearing() {
        return this.f;
    }

    public LatLngBounds getBounds() {
        return this.e;
    }

    public float getHeight() {
        return this.d;
    }

    public BitmapDescriptor getImage() {
        return this.a;
    }

    public LatLng getLocation() {
        return this.b;
    }

    public float getTransparency() {
        return this.i;
    }

    public float getWidth() {
        return this.c;
    }

    public float getZIndex() {
        return this.g;
    }

    public GroundOverlayOptions image(BitmapDescriptor bitmapDescriptor) {
        e03.h(bitmapDescriptor, "imageDescriptor must not be null");
        this.a = bitmapDescriptor;
        return this;
    }

    public boolean isClickable() {
        return this.l;
    }

    public boolean isVisible() {
        return this.h;
    }

    public GroundOverlayOptions position(LatLng latLng, float f, float f2) {
        e03.i("Position has already been set using positionFromBounds", this.e == null);
        e03.b(latLng != null, "Location must be specified");
        e03.b(f >= qf.HUE_RED, "Width must be non-negative");
        e03.b(f2 >= qf.HUE_RED, "Height must be non-negative");
        this.b = latLng;
        this.c = f;
        this.d = f2;
        return this;
    }

    public GroundOverlayOptions positionFromBounds(LatLngBounds latLngBounds) {
        LatLng latLng = this.b;
        e03.i("Position has already been set using position: ".concat(String.valueOf(latLng)), latLng == null);
        this.e = latLngBounds;
        return this;
    }

    public GroundOverlayOptions transparency(float f) {
        boolean z = false;
        if (f >= qf.HUE_RED && f <= 1.0f) {
            z = true;
        }
        e03.b(z, "Transparency must be in the range [0..1]");
        this.i = f;
        return this;
    }

    public GroundOverlayOptions visible(boolean z) {
        this.h = z;
        return this;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.p(parcel, 2, this.a.zza().asBinder());
        aj2.r(parcel, 3, getLocation(), i);
        float width = getWidth();
        aj2.x(parcel, 4, 4);
        parcel.writeFloat(width);
        float height = getHeight();
        aj2.x(parcel, 5, 4);
        parcel.writeFloat(height);
        aj2.r(parcel, 6, getBounds(), i);
        float bearing = getBearing();
        aj2.x(parcel, 7, 4);
        parcel.writeFloat(bearing);
        float zIndex = getZIndex();
        aj2.x(parcel, 8, 4);
        parcel.writeFloat(zIndex);
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 9, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        float transparency = getTransparency();
        aj2.x(parcel, 10, 4);
        parcel.writeFloat(transparency);
        float anchorU = getAnchorU();
        aj2.x(parcel, 11, 4);
        parcel.writeFloat(anchorU);
        float anchorV = getAnchorV();
        aj2.x(parcel, 12, 4);
        parcel.writeFloat(anchorV);
        boolean zIsClickable = isClickable();
        aj2.x(parcel, 13, 4);
        parcel.writeInt(zIsClickable ? 1 : 0);
        aj2.A(parcel, iZ);
    }

    public GroundOverlayOptions zIndex(float f) {
        this.g = f;
        return this;
    }

    public GroundOverlayOptions() {
        this.h = true;
        this.i = qf.HUE_RED;
        this.j = 0.5f;
        this.k = 0.5f;
        this.l = false;
    }

    public GroundOverlayOptions position(LatLng latLng, float f) {
        e03.i("Position has already been set using positionFromBounds", this.e == null);
        e03.b(latLng != null, "Location must be specified");
        e03.b(f >= qf.HUE_RED, "Width must be non-negative");
        this.b = latLng;
        this.c = f;
        this.d = -1.0f;
        return this;
    }
}
