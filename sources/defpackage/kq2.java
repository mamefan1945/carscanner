package defpackage;

import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.Parcelable;
import com.google.android.play.core.tasks.Task;
import com.google.android.play.core.tasks.Tasks;
import com.google.android.play.core.tasks.zzi;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kq2 implements zm3 {
    public static final zm2 g = new zm2("AssetPackServiceImpl");
    public static final Intent h = new Intent("com.google.android.play.core.assetmoduleservice.BIND_ASSET_MODULE_SERVICE").setPackage("com.android.vending");
    public final String a;
    public final j23 b;
    public final u73 c;
    public final up2 d;
    public final up2 e;
    public final AtomicBoolean f = new AtomicBoolean();

    public kq2(Context context, j23 j23Var, u73 u73Var) {
        this.a = context.getPackageName();
        this.b = j23Var;
        this.c = u73Var;
        if (y03.a(context)) {
            Context applicationContext = context.getApplicationContext();
            Context context2 = applicationContext != null ? applicationContext : context;
            dn3 dn3Var = dn3.zza;
            zm2 zm2Var = g;
            Intent intent = h;
            this.d = new up2(context2, zm2Var, "AssetPackService", intent, dn3Var);
            Context applicationContext2 = context.getApplicationContext();
            this.e = new up2(applicationContext2 != null ? applicationContext2 : context, zm2Var, "AssetPackService-keepAlive", intent, dn3Var);
        }
        g.a("AssetPackService initiated.", new Object[0]);
    }

    public static Bundle h() {
        Bundle bundle = new Bundle();
        bundle.putInt("playcore_version_code", 11003);
        ArrayList<Integer> arrayList = new ArrayList<>();
        arrayList.add(0);
        arrayList.add(1);
        bundle.putIntegerArrayList("supported_compression_formats", arrayList);
        ArrayList<Integer> arrayList2 = new ArrayList<>();
        arrayList2.add(1);
        arrayList2.add(2);
        bundle.putIntegerArrayList("supported_patch_formats", arrayList2);
        return bundle;
    }

    public static /* bridge */ /* synthetic */ Bundle j(HashMap map) {
        Bundle bundleH = h();
        ArrayList<? extends Parcelable> arrayList = new ArrayList<>();
        for (Map.Entry entry : map.entrySet()) {
            Bundle bundle = new Bundle();
            bundle.putString("installed_asset_module_name", (String) entry.getKey());
            bundle.putLong("installed_asset_module_version", ((Long) entry.getValue()).longValue());
            arrayList.add(bundle);
        }
        bundleH.putParcelableArrayList("installed_asset_module", arrayList);
        return bundleH;
    }

    @Override // defpackage.zm3
    public final Task a(HashMap map) {
        zm2 zm2Var = g;
        up2 up2Var = this.d;
        if (up2Var == null) {
            zm2Var.b("onError(%d)", -11);
            return Tasks.zza(new rb(-11));
        }
        zm2Var.d("syncPacks", new Object[0]);
        zzi zziVar = new zzi();
        up2Var.b(new nm2(this, zziVar, map, zziVar, (byte) 1), zziVar);
        return zziVar.zza();
    }

    @Override // defpackage.zm3
    public final void b(int i, String str) {
        i(i, 10, str);
    }

    @Override // defpackage.zm3
    public final Task c(int i, String str, String str2, int i2) {
        zm2 zm2Var = g;
        up2 up2Var = this.d;
        if (up2Var == null) {
            zm2Var.b("onError(%d)", -11);
            return Tasks.zza(new rb(-11));
        }
        zm2Var.d("getChunkFileDescriptor(%s, %s, %d, session=%d)", str, str2, Integer.valueOf(i2), Integer.valueOf(i));
        zzi zziVar = new zzi();
        up2Var.b(new ym2(this, zziVar, i, str, str2, i2, zziVar, (byte) 1), zziVar);
        return zziVar.zza();
    }

    @Override // defpackage.zm3
    public final synchronized void d() {
        byte b = 0;
        if (this.e == null) {
            g.e("Keep alive connection manager is not initialized.", new Object[0]);
            return;
        }
        zm2 zm2Var = g;
        zm2Var.d("keepAlive", new Object[0]);
        if (!this.f.compareAndSet(false, true)) {
            zm2Var.d("Service is already kept alive.", new Object[0]);
        } else {
            zzi zziVar = new zzi();
            this.e.b(new fo2(this, zziVar, zziVar, b), zziVar);
        }
    }

    @Override // defpackage.zm3
    public final void e(int i, String str, String str2, int i2) {
        up2 up2Var = this.d;
        if (up2Var == null) {
            throw new t13("The Play Store app is not installed or is an unofficial version.", i);
        }
        g.d("notifyChunkTransferred", new Object[0]);
        zzi zziVar = new zzi();
        up2Var.b(new ym2(this, zziVar, i, str, str2, i2, zziVar, (byte) 0), zziVar);
    }

    @Override // defpackage.zm3
    public final void f(int i) {
        up2 up2Var = this.d;
        if (up2Var == null) {
            throw new t13("The Play Store app is not installed or is an unofficial version.", i);
        }
        g.d("notifySessionFailed", new Object[0]);
        zzi zziVar = new zzi();
        up2Var.b(new sn2(this, zziVar, i, zziVar), zziVar);
    }

    @Override // defpackage.zm3
    public final void g(List list) {
        up2 up2Var = this.d;
        if (up2Var == null) {
            return;
        }
        g.d("cancelDownloads(%s)", list);
        zzi zziVar = new zzi();
        up2Var.b(new nm2(this, zziVar, list, zziVar, (byte) 0), zziVar);
    }

    public final void i(int i, int i2, String str) {
        up2 up2Var = this.d;
        if (up2Var == null) {
            throw new t13("The Play Store app is not installed or is an unofficial version.", i);
        }
        g.d("notifyModuleCompleted", new Object[0]);
        zzi zziVar = new zzi();
        up2Var.b(new ln2(this, zziVar, i, str, zziVar, i2), zziVar);
    }
}
