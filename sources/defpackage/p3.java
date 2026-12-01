package defpackage;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.ActivityResultRegistry;
import androidx.activity.result.contract.ActivityResultContract;
import androidx.core.app.ActivityOptionsCompat;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p3 extends ActivityResultLauncher {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ActivityResultRegistry b;
    public final /* synthetic */ String c;
    public final /* synthetic */ ActivityResultContract d;

    public /* synthetic */ p3(ActivityResultRegistry activityResultRegistry, String str, ActivityResultContract activityResultContract, byte b) {
        this.a = b;
        this.b = activityResultRegistry;
        this.c = str;
        this.d = activityResultContract;
    }

    @Override // androidx.activity.result.ActivityResultLauncher
    public final ActivityResultContract getContract() {
        byte b = this.a;
        return this.d;
    }

    @Override // androidx.activity.result.ActivityResultLauncher
    public final void launch(Object obj, ActivityOptionsCompat activityOptionsCompat) throws Exception {
        byte b = this.a;
        ActivityResultContract activityResultContract = this.d;
        String str = this.c;
        ActivityResultRegistry activityResultRegistry = this.b;
        switch (b) {
            case 0:
                ArrayList arrayList = activityResultRegistry.d;
                Object obj2 = activityResultRegistry.b.get(str);
                if (obj2 == null) {
                    kq0.l("Attempting to launch an unregistered ActivityResultLauncher with contract ", activityResultContract, " and input ", obj, ". You must ensure the ActivityResultLauncher is registered before calling launch().");
                    return;
                }
                int iIntValue = ((Number) obj2).intValue();
                arrayList.add(str);
                try {
                    activityResultRegistry.onLaunch(iIntValue, activityResultContract, obj, activityOptionsCompat);
                    return;
                } catch (Exception e) {
                    arrayList.remove(str);
                    throw e;
                }
            default:
                ArrayList arrayList2 = activityResultRegistry.d;
                Object obj3 = activityResultRegistry.b.get(str);
                if (obj3 == null) {
                    kq0.l("Attempting to launch an unregistered ActivityResultLauncher with contract ", activityResultContract, " and input ", obj, ". You must ensure the ActivityResultLauncher is registered before calling launch().");
                    return;
                }
                int iIntValue2 = ((Number) obj3).intValue();
                arrayList2.add(str);
                try {
                    activityResultRegistry.onLaunch(iIntValue2, activityResultContract, obj, activityOptionsCompat);
                    return;
                } catch (Exception e2) {
                    arrayList2.remove(str);
                    throw e2;
                }
        }
    }

    @Override // androidx.activity.result.ActivityResultLauncher
    public final void unregister() {
        byte b = this.a;
        String str = this.c;
        ActivityResultRegistry activityResultRegistry = this.b;
        switch (b) {
            case 0:
                activityResultRegistry.b(str);
                break;
            default:
                activityResultRegistry.b(str);
                break;
        }
    }
}
