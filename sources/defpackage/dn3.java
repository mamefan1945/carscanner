package defpackage;

import android.os.IBinder;
import android.os.IInterface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class dn3 implements xo2 {
    public static final /* synthetic */ dn3 zza = new dn3();

    @Override // defpackage.xo2
    public final Object zza(IBinder iBinder) {
        int i = ml3.a;
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.play.core.assetpacks.protocol.IAssetModuleService");
        return iInterfaceQueryLocalInterface instanceof zl3 ? (zl3) iInterfaceQueryLocalInterface : new vk3(iBinder, "com.google.android.play.core.assetpacks.protocol.IAssetModuleService", (byte) 6);
    }
}
