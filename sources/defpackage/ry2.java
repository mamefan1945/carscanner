package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.ads.rewarded.ServerSideVerificationOptions;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ry2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ry2> CREATOR = new ro2((byte) 5);
    public final String zza;
    public final String zzb;

    public ry2(ServerSideVerificationOptions serverSideVerificationOptions) {
        this(serverSideVerificationOptions.getUserId(), serverSideVerificationOptions.getCustomData());
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, str);
        aj2.s(parcel, 2, this.zzb);
        aj2.A(parcel, iZ);
    }

    public ry2(String str, String str2) {
        this.zza = str;
        this.zzb = str2;
    }
}
