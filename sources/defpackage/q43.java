package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q43 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<q43> CREATOR = new eo2((byte) 8);
    public final long zza;
    public final long zzb;
    public final boolean zzc;
    public final Bundle zzd;
    public final String zze;

    public q43(long j, long j2, boolean z, Bundle bundle, String str) {
        this.zza = j;
        this.zzb = j2;
        this.zzc = z;
        this.zzd = bundle;
        this.zze = str;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        long j = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 8);
        parcel.writeLong(j);
        long j2 = this.zzb;
        aj2.x(parcel, 2, 8);
        parcel.writeLong(j2);
        boolean z = this.zzc;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(z ? 1 : 0);
        aj2.n(parcel, 7, this.zzd);
        aj2.s(parcel, 8, this.zze);
        aj2.A(parcel, iZ);
    }
}
