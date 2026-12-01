package defpackage;

import android.accounts.Account;
import android.os.Parcel;
import com.google.android.gms.common.internal.IAccountAccessor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ol3 extends bj2 implements IAccountAccessor {
    @Override // com.google.android.gms.common.internal.IAccountAccessor
    public final Account zzb() {
        Parcel parcelG1 = g1(i1(), 2);
        Account account = (Account) yz2.a(parcelG1, Account.CREATOR);
        parcelG1.recycle();
        return account;
    }
}
