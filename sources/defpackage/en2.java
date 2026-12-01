package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.maps.GoogleMap;
import com.google.android.gms.maps.OnMapReadyCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class en2 extends jj2 {
    public final /* synthetic */ OnMapReadyCallback b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public en2(OnMapReadyCallback onMapReadyCallback) {
        super("com.google.android.gms.maps.internal.IOnMapReadyCallback", (byte) 4);
        this.b = onMapReadyCallback;
    }

    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        zb3 zb3Var;
        if (i != 1) {
            return false;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        if (strongBinder == null) {
            zb3Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.internal.IGoogleMapDelegate");
            zb3Var = iInterfaceQueryLocalInterface instanceof zb3 ? (zb3) iInterfaceQueryLocalInterface : new zb3(strongBinder, "com.google.android.gms.maps.internal.IGoogleMapDelegate", (byte) 3);
        }
        qz2.b(parcel);
        this.b.onMapReady(new GoogleMap(zb3Var));
        parcel2.writeNoException();
        return true;
    }
}
