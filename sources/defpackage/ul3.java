package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ul3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ul3> CREATOR = new eo2((byte) 27);
    public final int zza;
    public final int zzb;
    public final String zzc;
    public final long zzd;

    public ul3(int i, int i2, long j, String str) {
        this.zza = i;
        this.zzb = i2;
        this.zzc = str;
        this.zzd = j;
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
        aj2.s(parcel, 3, this.zzc);
        long j = this.zzd;
        aj2.x(parcel, 4, 8);
        parcel.writeLong(j);
        aj2.A(parcel, iZ);
    }
}
