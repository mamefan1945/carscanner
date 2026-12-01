package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.maps.model.MapCapabilities;
import com.google.android.gms.maps.u;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class do2 extends jj2 {
    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        dn2 sm2Var;
        if (i != 1) {
            return false;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        if (strongBinder == null) {
            sm2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IMapCapabilitiesDelegate");
            sm2Var = iInterfaceQueryLocalInterface instanceof dn2 ? (dn2) iInterfaceQueryLocalInterface : new sm2(strongBinder, "com.google.android.gms.maps.model.internal.IMapCapabilitiesDelegate", (byte) 3);
        }
        qz2.b(parcel);
        ((u) this).b.onMapCapabilitiesChanged(new MapCapabilities(sm2Var));
        parcel2.writeNoException();
        return true;
    }
}
