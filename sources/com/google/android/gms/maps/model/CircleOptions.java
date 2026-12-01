package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.eo2;
import defpackage.qf;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CircleOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<CircleOptions> CREATOR = new eo2((byte) 6);
    public LatLng a;
    public double b;
    public float c;
    public int d;
    public int e;
    public float f;
    public boolean g;
    public boolean h;
    public List i;

    public CircleOptions() {
        this.a = null;
        this.b = 0.0d;
        this.c = 10.0f;
        this.d = -16777216;
        this.e = 0;
        this.f = qf.HUE_RED;
        this.g = true;
        this.h = false;
        this.i = null;
    }

    public CircleOptions center(LatLng latLng) {
        e03.h(latLng, "center must not be null.");
        this.a = latLng;
        return this;
    }

    public CircleOptions clickable(boolean z) {
        this.h = z;
        return this;
    }

    public CircleOptions fillColor(int i) {
        this.e = i;
        return this;
    }

    public LatLng getCenter() {
        return this.a;
    }

    public int getFillColor() {
        return this.e;
    }

    public double getRadius() {
        return this.b;
    }

    public int getStrokeColor() {
        return this.d;
    }

    public List<PatternItem> getStrokePattern() {
        return this.i;
    }

    public float getStrokeWidth() {
        return this.c;
    }

    public float getZIndex() {
        return this.f;
    }

    public boolean isClickable() {
        return this.h;
    }

    public boolean isVisible() {
        return this.g;
    }

    public CircleOptions radius(double d) {
        this.b = d;
        return this;
    }

    public CircleOptions strokeColor(int i) {
        this.d = i;
        return this;
    }

    public CircleOptions strokePattern(List<PatternItem> list) {
        this.i = list;
        return this;
    }

    public CircleOptions strokeWidth(float f) {
        this.c = f;
        return this;
    }

    public CircleOptions visible(boolean z) {
        this.g = z;
        return this;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 2, getCenter(), i);
        double radius = getRadius();
        aj2.x(parcel, 3, 8);
        parcel.writeDouble(radius);
        float strokeWidth = getStrokeWidth();
        aj2.x(parcel, 4, 4);
        parcel.writeFloat(strokeWidth);
        int strokeColor = getStrokeColor();
        aj2.x(parcel, 5, 4);
        parcel.writeInt(strokeColor);
        int fillColor = getFillColor();
        aj2.x(parcel, 6, 4);
        parcel.writeInt(fillColor);
        float zIndex = getZIndex();
        aj2.x(parcel, 7, 4);
        parcel.writeFloat(zIndex);
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 8, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        boolean zIsClickable = isClickable();
        aj2.x(parcel, 9, 4);
        parcel.writeInt(zIsClickable ? 1 : 0);
        aj2.v(parcel, 10, getStrokePattern());
        aj2.A(parcel, iZ);
    }

    public CircleOptions zIndex(float f) {
        this.f = f;
        return this;
    }

    public CircleOptions(LatLng latLng, double d, float f, int i, int i2, float f2, boolean z, boolean z2, List list) {
        this.a = latLng;
        this.b = d;
        this.c = f;
        this.d = i;
        this.e = i2;
        this.f = f2;
        this.g = z;
        this.h = z2;
        this.i = list;
    }
}
