package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sm3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<sm3> CREATOR = new eo2((byte) 29);
    public final int zza;

    public sm3(int i) {
        this.zza = i;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(i2);
        aj2.A(parcel, iZ);
    }
}
