package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class na3 extends rq2 implements jw2 {
    public final /* synthetic */ qa3 a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public na3(qa3 qa3Var) {
        super("com.google.android.gms.ads.internal.client.IAdLoader");
        this.a = qa3Var;
    }

    @Override // defpackage.jw2
    public final void G(oh3 oh3Var, int i) {
        li3.c("This app is using a lightweight version of the Google Mobile Ads SDK that requires the latest Google Play services to be installed, but Google Play services is either missing or out of date.");
        ea3.zza.post(new h2(this, (byte) 25));
    }

    @Override // defpackage.jw2
    public final void U0(oh3 oh3Var) {
        G(oh3Var, 1);
    }

    @Override // defpackage.jw2
    public final boolean c() {
        return false;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            oh3 oh3Var = (oh3) sq2.a(parcel, oh3.CREATOR);
            sq2.b(parcel);
            G(oh3Var, 1);
            parcel2.writeNoException();
            return true;
        }
        if (i == 2) {
            parcel2.writeNoException();
            parcel2.writeString(null);
            return true;
        }
        if (i == 3) {
            parcel2.writeNoException();
            ClassLoader classLoader = sq2.a;
            parcel2.writeInt(0);
            return true;
        }
        if (i == 4) {
            parcel2.writeNoException();
            parcel2.writeString(null);
            return true;
        }
        if (i != 5) {
            return false;
        }
        oh3 oh3Var2 = (oh3) sq2.a(parcel, oh3.CREATOR);
        int i2 = parcel.readInt();
        sq2.b(parcel);
        G(oh3Var2, i2);
        parcel2.writeNoException();
        return true;
    }
}
