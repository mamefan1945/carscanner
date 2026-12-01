package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sa2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<sa2> CREATOR = new ro2(29);
    public String afmaVersion;
    public int buddyApkVersion;
    public int clientJarVersion;
    public boolean isClientJar;
    public boolean isLiteSdk;

    public sa2(int i, int i2) {
        this("afma-sdk-a-v" + i + "." + i2 + ".0", i, i2, true, false);
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 2, this.afmaVersion);
        int i2 = this.buddyApkVersion;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i2);
        int i3 = this.clientJarVersion;
        aj2.x(parcel, 4, 4);
        parcel.writeInt(i3);
        boolean z = this.isClientJar;
        aj2.x(parcel, 5, 4);
        parcel.writeInt(z ? 1 : 0);
        boolean z2 = this.isLiteSdk;
        aj2.x(parcel, 6, 4);
        parcel.writeInt(z2 ? 1 : 0);
        aj2.A(parcel, iZ);
    }

    public sa2(String str, int i, int i2, boolean z, boolean z2) {
        this.afmaVersion = str;
        this.buddyApkVersion = i;
        this.clientJarVersion = i2;
        this.isClientJar = z;
        this.isLiteSdk = z2;
    }
}
