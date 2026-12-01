package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ym2 extends gn2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ int b;
    public final /* synthetic */ String c;
    public final /* synthetic */ String d;
    public final /* synthetic */ int e;
    public final /* synthetic */ zzi f;
    public final /* synthetic */ kq2 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ ym2(kq2 kq2Var, zzi zziVar, int i, String str, String str2, int i2, zzi zziVar2, byte b) {
        super(zziVar);
        this.a = b;
        this.g = kq2Var;
        this.b = i;
        this.c = str;
        this.d = str2;
        this.e = i2;
        this.f = zziVar2;
    }

    @Override // defpackage.gn2
    public final void zza() {
        byte b = this.a;
        kq2 kq2Var = this.g;
        int i = this.b;
        String str = this.c;
        String str2 = this.d;
        int i2 = this.e;
        zzi zziVar = this.f;
        switch (b) {
            case 0:
                try {
                    zl3 zl3Var = (zl3) kq2Var.d.n;
                    String str3 = kq2Var.a;
                    Bundle bundle = new Bundle();
                    bundle.putInt("session_id", i);
                    bundle.putString("module_name", str);
                    bundle.putString("slice_id", str2);
                    bundle.putInt("chunk_number", i2);
                    Bundle bundleH = kq2.h();
                    so2 so2Var = new so2(kq2Var, zziVar, (byte) 2);
                    vk3 vk3Var = (vk3) zl3Var;
                    Parcel parcelI1 = vk3Var.i1();
                    parcelI1.writeString(str3);
                    int i3 = kh3.a;
                    parcelI1.writeInt(1);
                    bundle.writeToParcel(parcelI1, 0);
                    parcelI1.writeInt(1);
                    bundleH.writeToParcel(parcelI1, 0);
                    parcelI1.writeStrongBinder(so2Var);
                    vk3Var.k1(parcelI1, 6);
                } catch (RemoteException e) {
                    kq2.g.c(e, "notifyChunkTransferred", new Object[0]);
                    return;
                }
                break;
            default:
                try {
                    zl3 zl3Var2 = (zl3) kq2Var.d.n;
                    String str4 = kq2Var.a;
                    Bundle bundle2 = new Bundle();
                    bundle2.putInt("session_id", i);
                    bundle2.putString("module_name", str);
                    bundle2.putString("slice_id", str2);
                    bundle2.putInt("chunk_number", i2);
                    Bundle bundleH2 = kq2.h();
                    so2 so2Var2 = new so2(kq2Var, zziVar, (byte) 1);
                    vk3 vk3Var2 = (vk3) zl3Var2;
                    Parcel parcelI2 = vk3Var2.i1();
                    parcelI2.writeString(str4);
                    int i4 = kh3.a;
                    parcelI2.writeInt(1);
                    bundle2.writeToParcel(parcelI2, 0);
                    parcelI2.writeInt(1);
                    bundleH2.writeToParcel(parcelI2, 0);
                    parcelI2.writeStrongBinder(so2Var2);
                    vk3Var2.k1(parcelI2, 11);
                } catch (RemoteException e2) {
                    kq2.g.b("getChunkFileDescriptor(%s, %s, %d, session=%d)", str, str2, Integer.valueOf(i2), Integer.valueOf(i));
                    zziVar.zzd(new RuntimeException(e2));
                }
                break;
        }
    }
}
