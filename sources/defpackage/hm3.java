package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hm3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<hm3> CREATOR = new ro2(28);
    public final String zza;
    public long zzb;
    public j73 zzc;
    public final Bundle zzd;
    public final String zze;
    public final String zzf;
    public final String zzg;
    public final String zzh;

    public hm3(String str, long j, j73 j73Var, Bundle bundle, String str2, String str3, String str4, String str5) {
        this.zza = str;
        this.zzb = j;
        this.zzc = j73Var;
        this.zzd = bundle;
        this.zze = str2;
        this.zzf = str3;
        this.zzg = str4;
        this.zzh = str5;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, str);
        long j = this.zzb;
        aj2.x(parcel, 2, 8);
        parcel.writeLong(j);
        aj2.r(parcel, 3, this.zzc, i);
        aj2.n(parcel, 4, this.zzd);
        aj2.s(parcel, 5, this.zze);
        aj2.s(parcel, 6, this.zzf);
        aj2.s(parcel, 7, this.zzg);
        aj2.s(parcel, 8, this.zzh);
        aj2.A(parcel, iZ);
    }
}
