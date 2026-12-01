package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ht2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ht2> CREATOR = new ro2(2);
    public final int zza;
    public final boolean zzb;
    public final int zzc;
    public final boolean zzd;
    public final int zze;
    public final tb3 zzf;
    public final boolean zzg;
    public final int zzh;
    public final int zzi;
    public final boolean zzj;
    public final int zzk;

    public ht2(int i, boolean z, int i2, boolean z2, int i3, tb3 tb3Var, boolean z3, int i4, int i5, boolean z4, int i6) {
        this.zza = i;
        this.zzb = z;
        this.zzc = i2;
        this.zzd = z2;
        this.zze = i3;
        this.zzf = tb3Var;
        this.zzg = z3;
        this.zzh = i4;
        this.zzj = z4;
        this.zzi = i5;
        this.zzk = i6;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        boolean z = this.zzb;
        aj2.x(parcel, 2, 4);
        parcel.writeInt(z ? 1 : 0);
        int i3 = this.zzc;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i3);
        boolean z2 = this.zzd;
        aj2.x(parcel, 4, 4);
        parcel.writeInt(z2 ? 1 : 0);
        int i4 = this.zze;
        aj2.x(parcel, 5, 4);
        parcel.writeInt(i4);
        aj2.r(parcel, 6, this.zzf, i);
        boolean z3 = this.zzg;
        aj2.x(parcel, 7, 4);
        parcel.writeInt(z3 ? 1 : 0);
        int i5 = this.zzh;
        aj2.x(parcel, 8, 4);
        parcel.writeInt(i5);
        int i6 = this.zzi;
        aj2.x(parcel, 9, 4);
        parcel.writeInt(i6);
        boolean z4 = this.zzj;
        aj2.x(parcel, 10, 4);
        parcel.writeInt(z4 ? 1 : 0);
        int i7 = this.zzk;
        aj2.x(parcel, 11, 4);
        parcel.writeInt(i7);
        aj2.A(parcel, iZ);
    }
}
