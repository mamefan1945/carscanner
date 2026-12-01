package defpackage;

import android.content.Context;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class vm3 extends og3 {
    public abstract void g1(Bundle bundle, en3 en3Var);

    @Override // defpackage.og3
    public final boolean zza(int i, Parcel parcel, Parcel parcel2, int i2) {
        String[] packagesForUid;
        en3 en3Var = null;
        if (i == 2) {
            Parcelable.Creator creator = Bundle.CREATOR;
            Bundle bundle = (Bundle) kh3.a(parcel);
            IBinder strongBinder = parcel.readStrongBinder();
            if (strongBinder != null) {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.play.core.assetpacks.protocol.IAssetPackExtractionServiceCallback");
                en3Var = iInterfaceQueryLocalInterface instanceof en3 ? (en3) iInterfaceQueryLocalInterface : new en3(strongBinder);
            }
            g1(bundle, en3Var);
            return true;
        }
        if (i != 3) {
            return false;
        }
        Parcelable.Creator creator2 = Bundle.CREATOR;
        IBinder strongBinder2 = parcel.readStrongBinder();
        if (strongBinder2 != null) {
            IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.play.core.assetpacks.protocol.IAssetPackExtractionServiceCallback");
            en3Var = iInterfaceQueryLocalInterface2 instanceof en3 ? (en3) iInterfaceQueryLocalInterface2 : new en3(strongBinder2);
        }
        rr2 rr2Var = (rr2) this;
        rr2Var.a.a("clearAssetPackStorage AIDL call", new Object[0]);
        Context context = rr2Var.b;
        if (!y03.a(context) || (packagesForUid = context.getPackageManager().getPackagesForUid(Binder.getCallingUid())) == null || !Arrays.asList(packagesForUid).contains("com.android.vending")) {
            en3Var.s1(new Bundle());
            return true;
        }
        iu2.g(rr2Var.c.d());
        Bundle bundle2 = new Bundle();
        Parcel parcelI1 = en3Var.i1();
        parcelI1.writeInt(1);
        bundle2.writeToParcel(parcelI1, 0);
        en3Var.k1(parcelI1, 4);
        return true;
    }
}
