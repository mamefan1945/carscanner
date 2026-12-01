package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.eo2;
import defpackage.jj1;
import defpackage.qv2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FeatureLayerOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<FeatureLayerOptions> CREATOR = new eo2((byte) 16);
    public static final qv2 c;
    public final String a;
    public final String b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public String a;
        public String b;

        public FeatureLayerOptions build() {
            String str = this.a;
            if (str == null) {
                jj1.h("FeatureType must be specified.");
                return null;
            }
            if (!str.equals("DATASET") || this.b != null) {
                return new FeatureLayerOptions(this);
            }
            jj1.h("A datasetId must be specified for DATASET feature layers.");
            return null;
        }

        public Builder datasetId(String str) {
            this.b = str;
            return this;
        }

        public Builder featureType(String str) {
            e03.b(FeatureLayerOptions.c.contains(str), "Invalid FeatureType value");
            this.a = str;
            return this;
        }
    }

    static {
        int i = qv2.f;
        Object[] objArr = new Object[7];
        objArr[0] = "ADMINISTRATIVE_AREA_LEVEL_1";
        objArr[1] = "ADMINISTRATIVE_AREA_LEVEL_2";
        objArr[2] = "COUNTRY";
        objArr[3] = "LOCALITY";
        objArr[4] = "POSTAL_CODE";
        objArr[5] = "SCHOOL_DISTRICT";
        System.arraycopy(new String[]{"DATASET"}, 0, objArr, 6, 1);
        c = qv2.l(7, objArr);
    }

    public /* synthetic */ FeatureLayerOptions(Builder builder) {
        this.a = builder.a;
        this.b = builder.b;
    }

    public static Builder builder() {
        return new Builder();
    }

    public String getDatasetId() {
        return this.b;
    }

    public String getFeatureType() {
        return this.a;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, getFeatureType());
        aj2.s(parcel, 2, getDatasetId());
        aj2.A(parcel, iZ);
    }

    public FeatureLayerOptions(String str, String str2) {
        this.a = str;
        this.b = str2;
    }
}
