package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.play.core.tasks.zzi;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nm2 extends gn2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ zzi b;
    public final /* synthetic */ kq2 c;
    public final /* synthetic */ Object d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ nm2(kq2 kq2Var, zzi zziVar, Object obj, zzi zziVar2, byte b) {
        super(zziVar);
        this.a = b;
        this.c = kq2Var;
        this.d = obj;
        this.b = zziVar2;
    }

    @Override // defpackage.gn2
    public final void zza() {
        byte b = this.a;
        Object obj = this.d;
        kq2 kq2Var = this.c;
        zzi zziVar = this.b;
        switch (b) {
            case 0:
                List<String> list = (List) obj;
                ArrayList arrayList = new ArrayList(list.size());
                for (String str : list) {
                    Bundle bundle = new Bundle();
                    bundle.putString("module_name", str);
                    arrayList.add(bundle);
                }
                try {
                    zl3 zl3Var = (zl3) kq2Var.d.n;
                    String str2 = kq2Var.a;
                    Bundle bundleH = kq2.h();
                    so2 so2Var = new so2(kq2Var, zziVar, (byte) 0);
                    vk3 vk3Var = (vk3) zl3Var;
                    Parcel parcelI1 = vk3Var.i1();
                    parcelI1.writeString(str2);
                    parcelI1.writeTypedList(arrayList);
                    int i = kh3.a;
                    parcelI1.writeInt(1);
                    bundleH.writeToParcel(parcelI1, 0);
                    parcelI1.writeStrongBinder(so2Var);
                    vk3Var.k1(parcelI1, 14);
                } catch (RemoteException e) {
                    kq2.g.c(e, "cancelDownloads(%s)", list);
                }
                break;
            default:
                try {
                    zl3 zl3Var2 = (zl3) kq2Var.d.n;
                    String str3 = kq2Var.a;
                    Bundle bundleJ = kq2.j((HashMap) obj);
                    bp2 bp2Var = new bp2(kq2Var, zziVar, (byte) 0);
                    vk3 vk3Var2 = (vk3) zl3Var2;
                    Parcel parcelI2 = vk3Var2.i1();
                    parcelI2.writeString(str3);
                    int i2 = kh3.a;
                    parcelI2.writeInt(1);
                    bundleJ.writeToParcel(parcelI2, 0);
                    parcelI2.writeStrongBinder(bp2Var);
                    vk3Var2.k1(parcelI2, 5);
                } catch (RemoteException e2) {
                    kq2.g.c(e2, "syncPacks", new Object[0]);
                    zziVar.zzd(new RuntimeException(e2));
                    return;
                }
                break;
        }
    }
}
