package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.qf;
import defpackage.ro2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FeatureStyle extends AbstractSafeParcelable {
    public static final Parcelable.Creator<FeatureStyle> CREATOR = new ro2(17);
    public final Integer a;
    public final Integer b;
    public final Float c;
    public final Float d;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public Integer b;
        public Float c;
        public Float d;

        public FeatureStyle build() {
            return new FeatureStyle(this);
        }

        public Builder fillColor(int i) {
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder pointRadius(float f) {
            e03.b(f >= qf.HUE_RED, "Point radius cannot be negative.");
            e03.b(f <= 128.0f, "The max allowed pointRadius value is 128px.");
            this.d = Float.valueOf(f);
            return this;
        }

        public Builder strokeColor(int i) {
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder strokeWidth(float f) {
            e03.b(f >= qf.HUE_RED, "Stroke width cannot be negative.");
            this.c = Float.valueOf(f);
            return this;
        }
    }

    public /* synthetic */ FeatureStyle(Builder builder) {
        this.a = builder.a;
        this.b = builder.b;
        this.c = builder.c;
        this.d = builder.d;
    }

    public static Builder builder() {
        return new Builder();
    }

    public Integer getFillColor() {
        return this.a;
    }

    public Float getPointRadius() {
        return this.d;
    }

    public Integer getStrokeColor() {
        return this.b;
    }

    public Float getStrokeWidth() {
        return this.c;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.q(parcel, 1, getFillColor());
        aj2.q(parcel, 2, getStrokeColor());
        aj2.o(parcel, 3, getStrokeWidth());
        aj2.o(parcel, 4, getPointRadius());
        aj2.A(parcel, iZ);
    }

    public FeatureStyle(Integer num, Integer num2, Float f, Float f2) {
        this.a = num;
        this.b = num2;
        this.c = f;
        this.d = f2;
    }
}
