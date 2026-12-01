package defpackage;

import android.os.Bundle;
import com.google.android.play.core.assetpacks.AssetPackState;
import com.google.android.play.core.tasks.zzi;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bp2 extends ko2 {
    public final /* synthetic */ byte c;
    public final /* synthetic */ kq2 d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ bp2(kq2 kq2Var, zzi zziVar, byte b) {
        super(kq2Var, zziVar);
        this.c = b;
        this.d = kq2Var;
    }

    @Override // defpackage.ko2
    public void g1(Bundle bundle) {
        switch (this.c) {
            case 1:
                up2 up2Var = this.d.e;
                zzi zziVar = this.a;
                up2Var.c(zziVar);
                int i = bundle.getInt("error_code");
                kq2.g.b("onError(%d)", Integer.valueOf(i));
                zziVar.zzd(new rb(i));
                break;
            default:
                super.g1(bundle);
                break;
        }
    }

    @Override // defpackage.ko2
    public void i1(List list) {
        switch (this.c) {
            case 0:
                super.i1(list);
                ArrayList arrayList = new ArrayList();
                Iterator it = list.iterator();
                while (it.hasNext()) {
                    Bundle bundle = (Bundle) it.next();
                    kq2 kq2Var = this.d;
                    j23 j23Var = kq2Var.b;
                    u73 u73Var = kq2Var.c;
                    ArrayList arrayList2 = new ArrayList();
                    ot2 ot2Var = ot2.zza;
                    ArrayList<String> stringArrayList = bundle.getStringArrayList("pack_names");
                    HashMap map = new HashMap();
                    int size = stringArrayList.size();
                    for (int i = 0; i < size; i++) {
                        String str = stringArrayList.get(i);
                        map.put(str, AssetPackState.a(bundle, str, j23Var, u73Var, ot2Var));
                    }
                    int size2 = arrayList2.size();
                    int i2 = 0;
                    while (i2 < size2) {
                        Object obj = arrayList2.get(i2);
                        i2++;
                        String str2 = (String) obj;
                        map.put(str2, new lv2(str2, 4, 0, 0L, 0L, (int) Math.rint(0.0d), 1, "", ""));
                    }
                    bundle.getLong("total_bytes_to_download");
                    AssetPackState assetPackState = (AssetPackState) map.values().iterator().next();
                    if (assetPackState == null) {
                        kq2.g.b("onGetSessionStates: Bundle contained no pack.", new Object[0]);
                    }
                    int i3 = ((lv2) assetPackState).b;
                    if (i3 == 1 || i3 == 7 || i3 == 2 || i3 == 3) {
                        arrayList.add(((lv2) assetPackState).a);
                    }
                }
                this.a.zze(arrayList);
                break;
            default:
                super.i1(list);
                break;
        }
    }

    @Override // defpackage.ko2
    public void j1(Bundle bundle, Bundle bundle2) {
        switch (this.c) {
            case 1:
                super.j1(bundle, bundle2);
                kq2 kq2Var = this.d;
                if (!kq2Var.f.compareAndSet(true, false)) {
                    kq2.g.e("Expected keepingAlive to be true, but was false.", new Object[0]);
                }
                if (bundle.getBoolean("keep_alive")) {
                    kq2Var.d();
                }
                break;
            default:
                super.j1(bundle, bundle2);
                break;
        }
    }
}
