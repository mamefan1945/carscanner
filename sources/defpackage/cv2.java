package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cv2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<cv2> CREATOR = new eo2((byte) 4);
    public final int zza;
    public final int zzb;
    public final String zzc;
    public final int zzd;

    public cv2(int i, int i2, int i3, String str) {
        this.zza = i;
        this.zzb = i2;
        this.zzc = str;
        this.zzd = i3;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zzb;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        aj2.s(parcel, 2, this.zzc);
        int i3 = this.zzd;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i3);
        int i4 = this.zza;
        aj2.x(parcel, 1000, 4);
        parcel.writeInt(i4);
        aj2.A(parcel, iZ);
    }
}
