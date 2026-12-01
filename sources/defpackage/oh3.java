package defpackage;

import android.location.Location;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oh3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<oh3> CREATOR = new eo2(24);
    public final int zza;

    @Deprecated
    public final long zzb;
    public final Bundle zzc;

    @Deprecated
    public final int zzd;
    public final List zze;
    public final boolean zzf;
    public final int zzg;
    public final boolean zzh;
    public final String zzi;
    public final pb3 zzj;
    public final Location zzk;
    public final String zzl;
    public final Bundle zzm;
    public final Bundle zzn;
    public final List zzo;
    public final String zzp;
    public final String zzq;

    @Deprecated
    public final boolean zzr;
    public final tz2 zzs;
    public final int zzt;
    public final String zzu;
    public final List zzv;
    public final int zzw;
    public final String zzx;
    public final int zzy;
    public final long zzz;

    public oh3(int i, long j, Bundle bundle, int i2, List list, boolean z, int i3, boolean z2, String str, pb3 pb3Var, Location location, String str2, Bundle bundle2, Bundle bundle3, List list2, String str3, String str4, boolean z3, tz2 tz2Var, int i4, String str5, ArrayList arrayList, int i5, String str6, int i6, long j2) {
        this.zza = i;
        this.zzb = j;
        this.zzc = bundle == null ? new Bundle() : bundle;
        this.zzd = i2;
        this.zze = list;
        this.zzf = z;
        this.zzg = i3;
        this.zzh = z2;
        this.zzi = str;
        this.zzj = pb3Var;
        this.zzk = location;
        this.zzl = str2;
        this.zzm = bundle2 == null ? new Bundle() : bundle2;
        this.zzn = bundle3;
        this.zzo = list2;
        this.zzp = str3;
        this.zzq = str4;
        this.zzr = z3;
        this.zzs = tz2Var;
        this.zzt = i4;
        this.zzu = str5;
        this.zzv = arrayList == null ? new ArrayList() : arrayList;
        this.zzw = i5;
        this.zzx = str6;
        this.zzy = i6;
        this.zzz = j2;
    }

    public final boolean a(oh3 oh3Var) {
        return b2.A(oh3Var) && this.zza == oh3Var.zza && this.zzb == oh3Var.zzb && y23.s(this.zzc, oh3Var.zzc) && this.zzd == oh3Var.zzd && d72.i(this.zze, oh3Var.zze) && this.zzf == oh3Var.zzf && this.zzg == oh3Var.zzg && this.zzh == oh3Var.zzh && d72.i(this.zzi, oh3Var.zzi) && d72.i(this.zzj, oh3Var.zzj) && d72.i(this.zzk, oh3Var.zzk) && d72.i(this.zzl, oh3Var.zzl) && y23.s(this.zzm, oh3Var.zzm) && y23.s(this.zzn, oh3Var.zzn) && d72.i(this.zzo, oh3Var.zzo) && d72.i(this.zzp, oh3Var.zzp) && d72.i(this.zzq, oh3Var.zzq) && this.zzr == oh3Var.zzr && this.zzt == oh3Var.zzt && d72.i(this.zzu, oh3Var.zzu) && d72.i(this.zzv, oh3Var.zzv) && this.zzw == oh3Var.zzw && d72.i(this.zzx, oh3Var.zzx) && this.zzy == oh3Var.zzy;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof oh3)) {
            return false;
        }
        oh3 oh3Var = (oh3) obj;
        return a(oh3Var) && this.zzz == oh3Var.zzz;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.zza), Long.valueOf(this.zzb), this.zzc, Integer.valueOf(this.zzd), this.zze, Boolean.valueOf(this.zzf), Integer.valueOf(this.zzg), Boolean.valueOf(this.zzh), this.zzi, this.zzj, this.zzk, this.zzl, this.zzm, this.zzn, this.zzo, this.zzp, this.zzq, Boolean.valueOf(this.zzr), Integer.valueOf(this.zzt), this.zzu, this.zzv, Integer.valueOf(this.zzw), this.zzx, Integer.valueOf(this.zzy), Long.valueOf(this.zzz)});
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        long j = this.zzb;
        aj2.x(parcel, 2, 8);
        parcel.writeLong(j);
        aj2.n(parcel, 3, this.zzc);
        int i3 = this.zzd;
        aj2.x(parcel, 4, 4);
        parcel.writeInt(i3);
        aj2.t(parcel, 5, this.zze);
        boolean z = this.zzf;
        aj2.x(parcel, 6, 4);
        parcel.writeInt(z ? 1 : 0);
        int i4 = this.zzg;
        aj2.x(parcel, 7, 4);
        parcel.writeInt(i4);
        boolean z2 = this.zzh;
        aj2.x(parcel, 8, 4);
        parcel.writeInt(z2 ? 1 : 0);
        aj2.s(parcel, 9, this.zzi);
        aj2.r(parcel, 10, this.zzj, i);
        aj2.r(parcel, 11, this.zzk, i);
        aj2.s(parcel, 12, this.zzl);
        aj2.n(parcel, 13, this.zzm);
        aj2.n(parcel, 14, this.zzn);
        aj2.t(parcel, 15, this.zzo);
        aj2.s(parcel, 16, this.zzp);
        aj2.s(parcel, 17, this.zzq);
        boolean z3 = this.zzr;
        aj2.x(parcel, 18, 4);
        parcel.writeInt(z3 ? 1 : 0);
        aj2.r(parcel, 19, this.zzs, i);
        int i5 = this.zzt;
        aj2.x(parcel, 20, 4);
        parcel.writeInt(i5);
        aj2.s(parcel, 21, this.zzu);
        aj2.t(parcel, 22, this.zzv);
        int i6 = this.zzw;
        aj2.x(parcel, 23, 4);
        parcel.writeInt(i6);
        aj2.s(parcel, 24, this.zzx);
        int i7 = this.zzy;
        aj2.x(parcel, 25, 4);
        parcel.writeInt(i7);
        long j2 = this.zzz;
        aj2.x(parcel, 26, 8);
        parcel.writeLong(j2);
        aj2.A(parcel, iZ);
    }
}
