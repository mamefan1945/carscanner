package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import android.util.Pair;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.hm2;
import defpackage.tl3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class StrokeStyle extends AbstractSafeParcelable {
    public static final Parcelable.Creator<StrokeStyle> CREATOR = new tl3((byte) 24);
    public final float a;
    public final int b;
    public final int c;
    public final boolean d;
    public final StampStyle e;

    public StrokeStyle(float f, int i, int i2, boolean z, StampStyle stampStyle) {
        this.a = f;
        this.b = i;
        this.c = i2;
        this.d = z;
        this.e = stampStyle;
    }

    public static Builder colorBuilder(int i) {
        Builder builder = new Builder((hm2) null);
        builder.zza(i);
        return builder;
    }

    public static Builder gradientBuilder(int i, int i2) {
        Builder builder = new Builder((hm2) null);
        builder.zzb(i, i2);
        return builder;
    }

    public static Builder transparentColorBuilder() {
        Builder builder = new Builder((hm2) null);
        builder.zza(0);
        return builder;
    }

    public StampStyle getStamp() {
        return this.e;
    }

    public boolean isVisible() {
        return this.d;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 2, 4);
        parcel.writeFloat(this.a);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.b);
        aj2.x(parcel, 4, 4);
        parcel.writeInt(this.c);
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 5, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        aj2.r(parcel, 6, getStamp(), i);
        aj2.A(parcel, iZ);
    }

    public final float zza() {
        return this.a;
    }

    public final Pair zzb() {
        return new Pair(Integer.valueOf(this.b), Integer.valueOf(this.c));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public float a;
        public int b;
        public int c;
        public boolean d;
        public StampStyle e;

        public Builder(StrokeStyle strokeStyle) {
            this.a = strokeStyle.zza();
            Pair pairZzb = strokeStyle.zzb();
            this.b = ((Integer) pairZzb.first).intValue();
            this.c = ((Integer) pairZzb.second).intValue();
            this.d = strokeStyle.isVisible();
            this.e = strokeStyle.getStamp();
        }

        public StrokeStyle build() {
            return new StrokeStyle(this.a, this.b, this.c, this.d, this.e);
        }

        public Builder stamp(StampStyle stampStyle) {
            this.e = stampStyle;
            return this;
        }

        public final Builder zza(int i) {
            this.b = i;
            this.c = i;
            return this;
        }

        public final Builder zzb(int i, int i2) {
            this.b = i;
            this.c = i2;
            return this;
        }

        public final Builder zzc(boolean z) {
            this.d = z;
            return this;
        }

        public final Builder zzd(float f) {
            this.a = f;
            return this;
        }

        public /* synthetic */ Builder(hm2 hm2Var) {
        }

        private Builder() {
            throw null;
        }
    }
}
