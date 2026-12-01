package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.jj1;
import defpackage.tl3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class StyleSpan extends AbstractSafeParcelable {
    public static final Parcelable.Creator<StyleSpan> CREATOR = new tl3((byte) 25);
    public final StrokeStyle a;
    public final double b;

    public StyleSpan(int i, double d) {
        if (d <= 0.0d) {
            jj1.h("A style must be applied to some segments on a polyline.");
            throw null;
        }
        this.a = StrokeStyle.colorBuilder(i).build();
        this.b = d;
    }

    public double getSegments() {
        return this.b;
    }

    public StrokeStyle getStyle() {
        return this.a;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 2, getStyle(), i);
        double segments = getSegments();
        aj2.x(parcel, 3, 8);
        parcel.writeDouble(segments);
        aj2.A(parcel, iZ);
    }

    public StyleSpan(int i) {
        this.a = StrokeStyle.colorBuilder(i).build();
        this.b = 1.0d;
    }

    public StyleSpan(StrokeStyle strokeStyle) {
        this.a = strokeStyle;
        this.b = 1.0d;
    }

    public StyleSpan(StrokeStyle strokeStyle, double d) {
        if (d > 0.0d) {
            this.a = strokeStyle;
            this.b = d;
        } else {
            jj1.h("A style must be applied to some segments on a polyline.");
            throw null;
        }
    }
}
