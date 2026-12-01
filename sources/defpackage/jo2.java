package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jo2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<jo2> CREATOR = new ro2(0);
    public final int zza;
    public final int zzb;
    public final long zzc;
    public final long zzd;

    public jo2(int i, int i2, long j, long j2) {
        this.zza = i;
        this.zzb = i2;
        this.zzc = j;
        this.zzd = j2;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof jo2) {
            jo2 jo2Var = (jo2) obj;
            if (this.zza == jo2Var.zza && this.zzb == jo2Var.zzb && this.zzc == jo2Var.zzc && this.zzd == jo2Var.zzd) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.zzb), Integer.valueOf(this.zza), Long.valueOf(this.zzd), Long.valueOf(this.zzc)});
    }

    public final String toString() {
        int i = this.zza;
        int length = String.valueOf(i).length();
        int i2 = this.zzb;
        int length2 = String.valueOf(i2).length();
        long j = this.zzd;
        int length3 = String.valueOf(j).length();
        long j2 = this.zzc;
        StringBuilder sb = new StringBuilder(length + 50 + length2 + 18 + length3 + 17 + String.valueOf(j2).length());
        sb.append("NetworkLocationStatus: Wifi status: ");
        sb.append(i);
        sb.append(" Cell status: ");
        sb.append(i2);
        sb.append(" elapsed time NS: ");
        sb.append(j);
        sb.append(" system time ms: ");
        sb.append(j2);
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        int i3 = this.zzb;
        aj2.x(parcel, 2, 4);
        parcel.writeInt(i3);
        long j = this.zzc;
        aj2.x(parcel, 3, 8);
        parcel.writeLong(j);
        long j2 = this.zzd;
        aj2.x(parcel, 4, 8);
        parcel.writeLong(j2);
        aj2.A(parcel, iZ);
    }
}
