package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import android.util.Log;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.d72;
import defpackage.e03;
import defpackage.h00;
import defpackage.qf;
import defpackage.qf0;
import defpackage.ro2;
import defpackage.uv;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PatternItem extends AbstractSafeParcelable {
    public static final Parcelable.Creator<PatternItem> CREATOR = new ro2(25);
    public final int a;
    public final Float b;

    public PatternItem(int i, Float f) {
        boolean z = true;
        if (i != 1 && (f == null || f.floatValue() < qf.HUE_RED)) {
            z = false;
        }
        e03.b(z, "Invalid PatternItem: type=" + i + " length=" + f);
        this.a = i;
        this.b = f;
    }

    public static ArrayList a(ArrayList arrayList) {
        if (arrayList == null) {
            return null;
        }
        ArrayList arrayList2 = new ArrayList(arrayList.size());
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            PatternItem uvVar = (PatternItem) obj;
            if (uvVar == null) {
                uvVar = null;
            } else {
                Float f = uvVar.b;
                int i2 = uvVar.a;
                if (i2 == 0) {
                    e03.i("length must not be null.", f != null);
                    uvVar = new uv(f.floatValue());
                } else if (i2 == 1) {
                    uvVar = new h00(1, null);
                } else if (i2 != 2) {
                    Log.w("PatternItem", "Unknown PatternItem type: " + i2);
                } else {
                    e03.i("length must not be null.", f != null);
                    uvVar = new qf0(f.floatValue());
                }
            }
            arrayList2.add(uvVar);
        }
        return arrayList2;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof PatternItem)) {
            return false;
        }
        PatternItem patternItem = (PatternItem) obj;
        return this.a == patternItem.a && d72.i(this.b, patternItem.b);
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.a), this.b});
    }

    public String toString() {
        return "[PatternItem: type=" + this.a + " length=" + this.b + "]";
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.a);
        aj2.o(parcel, 3, this.b);
        aj2.A(parcel, iZ);
    }
}
