package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xu2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<xu2> CREATOR = new eo2((byte) 3);
    public final String zza;
    public final boolean zzb;
    public final int zzc;
    public final String zzd;

    public xu2(String str, int i, String str2, boolean z) {
        this.zza = str;
        this.zzb = z;
        this.zzc = i;
        this.zzd = str2;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, str);
        boolean z = this.zzb;
        aj2.x(parcel, 2, 4);
        parcel.writeInt(z ? 1 : 0);
        int i2 = this.zzc;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i2);
        aj2.s(parcel, 4, this.zzd);
        aj2.A(parcel, iZ);
    }
}
