package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.maps.model.FeatureClickEvent;
import com.google.android.gms.maps.model.b;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ao2 extends jj2 {
    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        oi3 oi3Var;
        if (i != 1) {
            return false;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        if (strongBinder == null) {
            oi3Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IFeatureClickEventDelegate");
            oi3Var = iInterfaceQueryLocalInterface instanceof oi3 ? (oi3) iInterfaceQueryLocalInterface : new oi3(strongBinder, "com.google.android.gms.maps.model.internal.IFeatureClickEventDelegate", (byte) 3);
        }
        qz2.b(parcel);
        ((b) this).b.onFeatureClick(new FeatureClickEvent(oi3Var));
        parcel2.writeNoException();
        return true;
    }
}
