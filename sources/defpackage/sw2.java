package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.ads.VersionInfo;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sw2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<sw2> CREATOR = new ro2((byte) 4);
    public final int zza;
    public final int zzb;
    public final int zzc;

    public sw2(int i, int i2, int i3) {
        this.zza = i;
        this.zzb = i2;
        this.zzc = i3;
    }

    public static sw2 a(VersionInfo versionInfo) {
        return new sw2(versionInfo.getMajorVersion(), versionInfo.getMinorVersion(), versionInfo.getMicroVersion());
    }

    public final boolean equals(Object obj) {
        if (obj != null && (obj instanceof sw2)) {
            sw2 sw2Var = (sw2) obj;
            if (sw2Var.zzc == this.zzc && sw2Var.zzb == this.zzb && sw2Var.zza == this.zza) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return Arrays.hashCode(new int[]{this.zza, this.zzb, this.zzc});
    }

    public final String toString() {
        return this.zza + "." + this.zzb + "." + this.zzc;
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
        int i4 = this.zzc;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i4);
        aj2.A(parcel, iZ);
    }
}
