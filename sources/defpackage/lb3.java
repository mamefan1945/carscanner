package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lb3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<lb3> CREATOR = new eo2((byte) 14);
    public final String zza;
    public final int zzb;
    public final oh3 zzc;
    public final int zzd;

    public lb3(String str, int i, oh3 oh3Var, int i2) {
        this.zza = str;
        this.zzb = i;
        this.zzc = oh3Var;
        this.zzd = i2;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof lb3)) {
            return false;
        }
        lb3 lb3Var = (lb3) obj;
        return this.zza.equals(lb3Var.zza) && this.zzb == lb3Var.zzb && this.zzc.a(lb3Var.zzc);
    }

    public final int hashCode() {
        return Objects.hash(this.zza, Integer.valueOf(this.zzb), this.zzc);
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, str);
        int i2 = this.zzb;
        aj2.x(parcel, 2, 4);
        parcel.writeInt(i2);
        aj2.r(parcel, 3, this.zzc, i);
        int i3 = this.zzd;
        aj2.x(parcel, 4, 4);
        parcel.writeInt(i3);
        aj2.A(parcel, iZ);
    }
}
