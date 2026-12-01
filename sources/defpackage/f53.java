package defpackage;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.MuteThisAdReason;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f53 implements MuteThisAdReason {
    public final String a;
    public final a53 b;

    public f53(a53 a53Var) {
        String string;
        this.b = a53Var;
        try {
            v43 v43Var = (v43) a53Var;
            Parcel parcelM1 = v43Var.m1(v43Var.i1(), 1);
            string = parcelM1.readString();
            parcelM1.recycle();
        } catch (RemoteException e) {
            li3.d("", e);
            string = null;
        }
        this.a = string;
    }

    @Override // com.google.android.gms.ads.MuteThisAdReason
    public final String getDescription() {
        return this.a;
    }

    public final String toString() {
        return this.a;
    }
}
