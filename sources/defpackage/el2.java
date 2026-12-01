package defpackage;

import android.accounts.Account;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class el2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<el2> CREATOR = new qh(21);
    public final int a;
    public final Account b;
    public final int c;
    public final GoogleSignInAccount d;

    public el2(int i, Account account, int i2, GoogleSignInAccount googleSignInAccount) {
        this.a = i;
        this.b = account;
        this.c = i2;
        this.d = googleSignInAccount;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.r(parcel, 2, this.b, i);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c);
        aj2.r(parcel, 4, this.d, i);
        aj2.A(parcel, iZ);
    }
}
