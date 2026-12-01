package defpackage;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdError;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rw2 implements az0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ hw2 b;

    public /* synthetic */ rw2(hw2 hw2Var, byte b) {
        this.a = b;
        this.b = hw2Var;
    }

    @Override // defpackage.az0
    public final void f(AdError adError) {
        byte b = this.a;
        hw2 hw2Var = this.b;
        switch (b) {
            case 0:
                try {
                    j73 j73VarA = adError.a();
                    Parcel parcelI1 = hw2Var.i1();
                    sq2.c(parcelI1, j73VarA);
                    hw2Var.n1(parcelI1, 3);
                } catch (RemoteException e) {
                    li3.d("", e);
                }
                break;
            default:
                try {
                    j73 j73VarA2 = adError.a();
                    Parcel parcelI2 = hw2Var.i1();
                    sq2.c(parcelI2, j73VarA2);
                    hw2Var.n1(parcelI2, 3);
                } catch (RemoteException e2) {
                    li3.d("", e2);
                    return;
                }
                break;
        }
    }
}
