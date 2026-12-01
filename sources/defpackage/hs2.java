package defpackage;

import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import androidx.core.app.NotificationCompat;
import com.google.android.play.core.assetpacks.AssetPackState;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hs2 extends sz2 {
    public final u43 e;
    public final w13 f;
    public final q23 g;
    public final bz2 h;
    public final j23 i;
    public final q23 j;
    public final q23 k;
    public final u73 l;
    public final Handler m;

    public hs2(Context context, u43 u43Var, w13 w13Var, q23 q23Var, j23 j23Var, bz2 bz2Var, q23 q23Var2, q23 q23Var3, u73 u73Var) {
        super(new zm2("AssetPackServiceListenerRegistry"), new IntentFilter("com.google.android.play.core.assetpacks.receiver.ACTION_SESSION_UPDATE"), context);
        this.m = new Handler(Looper.getMainLooper());
        this.e = u43Var;
        this.f = w13Var;
        this.g = q23Var;
        this.i = j23Var;
        this.h = bz2Var;
        this.j = q23Var2;
        this.k = q23Var3;
        this.l = u73Var;
    }

    @Override // defpackage.sz2
    public final void a(Intent intent) {
        final Bundle bundleExtra = intent.getBundleExtra("com.google.android.play.core.assetpacks.receiver.EXTRA_SESSION_STATE");
        if (bundleExtra == null) {
            this.zza.b("Empty bundle received from broadcast.", new Object[0]);
            return;
        }
        ArrayList<String> stringArrayList = bundleExtra.getStringArrayList("pack_names");
        if (stringArrayList == null || stringArrayList.size() != 1) {
            this.zza.b("Corrupt bundle received from broadcast.", new Object[0]);
            return;
        }
        final lv2 lv2VarA = AssetPackState.a(bundleExtra, stringArrayList.get(0), this.i, this.l, ss2.zza);
        this.zza.a("ListenerRegistryBroadcastReceiver.onReceive: %s", lv2VarA);
        if (((PendingIntent) bundleExtra.getParcelable("confirmation_intent")) != null) {
            this.h.getClass();
        }
        ((Executor) this.k.mo70a()).execute(new Runnable() { // from class: br2
            @Override // java.lang.Runnable
            public final void run() {
                hs2 hs2Var = this.zza;
                final Bundle bundle = bundleExtra;
                AssetPackState assetPackState = lv2VarA;
                final u43 u43Var = hs2Var.e;
                u43Var.getClass();
                if (((Boolean) u43Var.c(new s43() { // from class: a33
                    @Override // defpackage.s43
                    public final Object a() {
                        u43 u43Var2 = u43Var;
                        Bundle bundle2 = bundle;
                        HashMap map = u43Var2.d;
                        int i = bundle2.getInt("session_id");
                        if (i == 0) {
                            return Boolean.TRUE;
                        }
                        Integer numValueOf = Integer.valueOf(i);
                        if (!map.containsKey(numValueOf)) {
                            return Boolean.TRUE;
                        }
                        n43 n43Var = (n43) map.get(numValueOf);
                        if (n43Var.c.d == 6) {
                            return Boolean.FALSE;
                        }
                        ArrayList<String> stringArrayList2 = bundle2.getStringArrayList("pack_names");
                        if (stringArrayList2 == null || stringArrayList2.isEmpty()) {
                            throw new t13("Session without pack received.");
                        }
                        return Boolean.valueOf(!gw.y(n43Var.c.d, bundle2.getInt(e03.I(NotificationCompat.CATEGORY_STATUS, stringArrayList2.get(0)))));
                    }
                })).booleanValue()) {
                    hs2Var.m.post(new cs2(hs2Var, assetPackState));
                    ((zm3) hs2Var.g.mo70a()).d();
                }
            }
        });
        ((Executor) this.j.mo70a()).execute(new Runnable() { // from class: vq2
            /* JADX WARN: Type inference fix 'apply assigned field type' failed
            java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
            	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
            	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
            	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
             */
            @Override // java.lang.Runnable
            public final void run() {
                jl0 jl0VarA;
                hs2 hs2Var = this.zza;
                final Bundle bundle = bundleExtra;
                final u43 u43Var = hs2Var.e;
                u43Var.getClass();
                if (!((Boolean) u43Var.c(new s43() { // from class: d33
                    @Override // defpackage.s43
                    public final Object a() {
                        u43 u43Var2 = u43Var;
                        Bundle bundle2 = bundle;
                        HashMap map = u43Var2.d;
                        q23 q23Var = u43Var2.b;
                        int i = bundle2.getInt("session_id");
                        if (i == 0) {
                            return Boolean.FALSE;
                        }
                        Integer numValueOf = Integer.valueOf(i);
                        boolean z = true;
                        if (map.containsKey(numValueOf)) {
                            l43 l43Var = u43Var2.b(i).c;
                            String str = l43Var.a;
                            int i2 = bundle2.getInt(e03.I(NotificationCompat.CATEGORY_STATUS, str));
                            int i3 = l43Var.d;
                            if (gw.y(i3, i2)) {
                                u43.f.a("Found stale update for session %s with status %d.", numValueOf, Integer.valueOf(i3));
                                int i4 = l43Var.d;
                                if (i4 == 4) {
                                    ((zm3) q23Var.mo70a()).b(i, str);
                                } else if (i4 == 5) {
                                    ((zm3) q23Var.mo70a()).f(i);
                                } else if (i4 == 6) {
                                    ((zm3) q23Var.mo70a()).g(Arrays.asList(str));
                                }
                            } else {
                                l43Var.d = i2;
                                if (i2 == 5 || i2 == 6 || i2 == 4) {
                                    u43Var2.c(new u23(u43Var2, i));
                                    u43Var2.c.a(str);
                                } else {
                                    ArrayList arrayList = l43Var.f;
                                    int size = arrayList.size();
                                    int i5 = 0;
                                    while (i5 < size) {
                                        Object obj = arrayList.get(i5);
                                        i5++;
                                        o43 o43Var = (o43) obj;
                                        ArrayList parcelableArrayList = bundle2.getParcelableArrayList(e03.L("chunk_intents", str, o43Var.a));
                                        if (parcelableArrayList != null) {
                                            for (int i6 = 0; i6 < parcelableArrayList.size(); i6++) {
                                                if (parcelableArrayList.get(i6) != null && ((Intent) parcelableArrayList.get(i6)).getData() != null) {
                                                    ((y33) o43Var.d.get(i6)).a = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        } else {
                            ArrayList<String> stringArrayList2 = bundle2.getStringArrayList("pack_names");
                            if (stringArrayList2 == null || stringArrayList2.isEmpty()) {
                                throw new t13("Session without pack received.");
                            }
                            String str2 = stringArrayList2.get(0);
                            long j = bundle2.getLong(e03.I("pack_version", str2));
                            String string = bundle2.getString(e03.I("pack_version_tag", str2), "");
                            int i7 = bundle2.getInt(e03.I(NotificationCompat.CATEGORY_STATUS, str2));
                            long j2 = bundle2.getLong(e03.I("total_bytes_to_download", str2));
                            List<String> stringArrayList3 = bundle2.getStringArrayList(e03.I("slice_ids", str2));
                            ArrayList arrayList2 = new ArrayList();
                            if (stringArrayList3 == null) {
                                stringArrayList3 = Collections.EMPTY_LIST;
                            }
                            for (String str3 : stringArrayList3) {
                                List parcelableArrayList2 = bundle2.getParcelableArrayList(e03.L("chunk_intents", str2, str3));
                                ArrayList arrayList3 = new ArrayList();
                                if (parcelableArrayList2 == null) {
                                    parcelableArrayList2 = Collections.EMPTY_LIST;
                                }
                                Iterator it = parcelableArrayList2.iterator();
                                while (it.hasNext()) {
                                    boolean z2 = ((Intent) it.next()) != null ? z : false;
                                    y33 y33Var = new y33();
                                    y33Var.a = z2;
                                    arrayList3.add(y33Var);
                                    z = true;
                                }
                                String string2 = bundle2.getString(e03.L("uncompressed_hash_sha256", str2, str3));
                                long j3 = bundle2.getLong(e03.L("uncompressed_size", str2, str3));
                                int i8 = bundle2.getInt(e03.L("patch_format", str2, str3), 0);
                                arrayList2.add(i8 != 0 ? new o43(str3, string2, j3, arrayList3, 0, i8) : new o43(str3, string2, j3, arrayList3, bundle2.getInt(e03.L("compression_format", str2, str3), 0), 0));
                                z = true;
                            }
                            map.put(Integer.valueOf(i), new n43(i, bundle2.getInt("app_version_code"), new l43(str2, j, i7, j2, arrayList2, string)));
                        }
                        return Boolean.TRUE;
                    }
                })).booleanValue()) {
                    return;
                }
                w13 w13Var = hs2Var.f;
                q23 q23Var = w13Var.h;
                zm2 zm2Var = w13.k;
                zm2Var.a("Run extractor loop", new Object[0]);
                AtomicBoolean atomicBoolean = w13Var.j;
                if (!atomicBoolean.compareAndSet(false, true)) {
                    zm2Var.e("runLoop already looping; return", new Object[0]);
                    return;
                }
                while (true) {
                    try {
                        jl0VarA = w13Var.i.a();
                    } catch (t13 e) {
                        zm2Var.b("Error while getting next extraction task: %s", e.getMessage());
                        int i = e.a;
                        if (i >= 0) {
                            ((zm3) q23Var.mo70a()).f(i);
                            w13Var.a(i, e);
                        }
                        jl0VarA = null;
                    }
                    if (jl0VarA == null) {
                        atomicBoolean.set(false);
                        return;
                    }
                    try {
                        if (jl0VarA instanceof o03) {
                            w13Var.b.a((o03) jl0VarA);
                        } else if (jl0VarA instanceof i93) {
                            w13Var.c.a((i93) jl0VarA);
                        } else if (jl0VarA instanceof f63) {
                            w13Var.d.a((f63) jl0VarA);
                        } else if (jl0VarA instanceof t63) {
                            w13Var.e.a((t63) jl0VarA);
                        } else if (jl0VarA instanceof d83) {
                            w13Var.f.a((d83) jl0VarA);
                        } else if (jl0VarA instanceof l83) {
                            w13Var.g.a((l83) jl0VarA);
                        } else {
                            zm2Var.b("Unknown task type: %s", jl0VarA.getClass().getName());
                        }
                    } catch (Exception e2) {
                        zm2Var.b("Error during extraction task: %s", e2.getMessage());
                        ((zm3) q23Var.mo70a()).f(jl0VarA.a);
                        w13Var.a(jl0VarA.a, e2);
                    }
                }
            }
        });
    }
}
