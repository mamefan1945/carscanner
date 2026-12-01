package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class iy2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<iy2> CREATOR = new eo2((byte) 5);
    public final String zza;
    public final int zzb;

    public iy2(String str, int i) {
        this.zza = str;
        this.zzb = i;
    }

    public final boolean equals(Object obj) {
        if (obj != null && (obj instanceof iy2)) {
            iy2 iy2Var = (iy2) obj;
            if (d72.i(this.zza, iy2Var.zza)) {
                if (d72.i(Integer.valueOf(this.zzb), Integer.valueOf(iy2Var.zzb))) {
                    return true;
                }
            }
        }
        return false;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{this.zza, Integer.valueOf(this.zzb)});
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 2, str);
        int i2 = this.zzb;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i2);
        aj2.A(parcel, iZ);
    }
}
