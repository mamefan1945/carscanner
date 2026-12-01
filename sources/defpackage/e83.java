package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import android.os.WorkSource;
import android.util.Log;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.location.LocationRequest;
import java.lang.reflect.Method;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e83 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<e83> CREATOR = new ro2(10);
    public final LocationRequest a;

    public e83(LocationRequest locationRequest, ArrayList arrayList, boolean z, boolean z2, boolean z3, boolean z4, long j) {
        WorkSource workSource;
        LocationRequest.Builder builder = new LocationRequest.Builder(locationRequest);
        if (arrayList != null) {
            if (arrayList.isEmpty()) {
                workSource = null;
            } else {
                WorkSource workSource2 = new WorkSource();
                int size = arrayList.size();
                int i = 0;
                while (i < size) {
                    int i2 = i + 1;
                    un unVar = (un) arrayList.get(i);
                    int i3 = unVar.uid;
                    String str = unVar.packageName;
                    Method method = dh2.b;
                    if (method != null) {
                        try {
                            method.invoke(workSource2, Integer.valueOf(i3), str == null ? "" : str);
                        } catch (Exception e) {
                            Log.wtf("WorkSourceUtil", "Unable to assign blame through WorkSource", e);
                        }
                    } else {
                        Method method2 = dh2.a;
                        if (method2 != null) {
                            try {
                                method2.invoke(workSource2, Integer.valueOf(i3));
                            } catch (Exception e2) {
                                Log.wtf("WorkSourceUtil", "Unable to assign blame through WorkSource", e2);
                            }
                        }
                    }
                    i = i2;
                }
                workSource = workSource2;
            }
            builder.m = workSource;
        }
        if (z) {
            builder.setGranularity(1);
        }
        if (z2) {
            builder.k = 2;
        }
        if (z3) {
            builder.l = true;
        }
        if (z4) {
            builder.setWaitForAccurateLocation(true);
        }
        if (j != hu0.MAX_VALUE) {
            builder.setMaxUpdateAgeMillis(j);
        }
        this.a = builder.build();
    }

    public final boolean equals(Object obj) {
        if (obj instanceof e83) {
            return d72.i(this.a, ((e83) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return this.a.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 1, this.a, i);
        aj2.A(parcel, iZ);
    }
}
