package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.nativead.NativeAd;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ww2 extends NativeAd.AdChoicesInfo {
    public final ArrayList a = new ArrayList();
    public final String b;

    public ww2(it2 it2Var) {
        kt2 jt2Var;
        try {
            Parcel parcelM1 = it2Var.m1(it2Var.i1(), 2);
            String string = parcelM1.readString();
            parcelM1.recycle();
            this.b = string;
        } catch (RemoteException e) {
            li3.d("", e);
            this.b = "";
        }
        try {
            Parcel parcelM2 = it2Var.m1(it2Var.i1(), 3);
            ArrayList arrayList = parcelM2.readArrayList(sq2.a);
            parcelM2.recycle();
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                if (obj instanceof IBinder) {
                    IBinder iBinder = (IBinder) obj;
                    int i2 = gt2.f;
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
                    jt2Var = iInterfaceQueryLocalInterface instanceof kt2 ? (kt2) iInterfaceQueryLocalInterface : new jt2(iBinder);
                } else {
                    jt2Var = null;
                }
                if (jt2Var != null) {
                    this.a.add(new xw2(jt2Var));
                }
            }
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.AdChoicesInfo
    public final List getImages() {
        return this.a;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.AdChoicesInfo
    public final CharSequence getText() {
        return this.b;
    }
}
