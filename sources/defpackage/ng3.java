package defpackage;

import android.os.Handler;
import android.os.Looper;
import com.google.android.play.core.tasks.OnSuccessListener;
import com.google.android.play.core.tasks.Task;
import java.io.File;
import java.io.IOException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ng3 {
    public static final zm2 e = new zm2("AssetPackManager");
    public final iu2 a;
    public final q23 b;
    public final hs2 c;
    public final q23 d;

    public ng3(iu2 iu2Var, q23 q23Var, hs2 hs2Var, q23 q23Var2) {
        new Handler(Looper.getMainLooper());
        this.a = iu2Var;
        this.b = q23Var;
        this.c = hs2Var;
        this.d = q23Var2;
    }

    public final void a(boolean z) {
        t8 t8Var;
        hs2 hs2Var = this.c;
        synchronized (hs2Var) {
            t8Var = hs2Var.c;
        }
        boolean z2 = t8Var != null;
        this.c.c(z);
        if (!z || z2) {
            return;
        }
        ((Executor) this.d.mo70a()).execute(new Runnable() { // from class: ee3
            /* JADX WARN: Type inference fix 'apply assigned field type' failed
            java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$ArrayArg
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
                ng3 ng3Var = this.zza;
                q23 q23Var = ng3Var.d;
                zm3 zm3Var = (zm3) ng3Var.b.mo70a();
                final iu2 iu2Var = ng3Var.a;
                iu2Var.getClass();
                HashMap map = new HashMap();
                zm2 zm2Var = iu2.c;
                HashMap map2 = new HashMap();
                try {
                    ArrayList arrayListE = iu2Var.e();
                    int size = arrayListE.size();
                    int i = 0;
                    while (i < size) {
                        Object obj = arrayListE.get(i);
                        i++;
                        File file = (File) obj;
                        String strL = iu2Var.l(file.getName());
                        hv2 hv2Var = null;
                        if (strL != null) {
                            File file2 = new File(strL, "assets");
                            if (file2.isDirectory()) {
                                hv2Var = new hv2(strL, file2.getCanonicalPath());
                            } else {
                                zm2Var.b("Failed to find assets directory: %s", file2);
                            }
                        }
                        if (hv2Var != null) {
                            map2.put(file.getName(), hv2Var);
                        }
                    }
                } catch (IOException e2) {
                    zm2Var.b("Could not process directory while scanning installed packs: %s", e2);
                }
                for (String str : map2.keySet()) {
                    map.put(str, Long.valueOf(iu2.b(new File(new File(iu2Var.d(), str), String.valueOf((int) iu2.b(new File(iu2Var.d(), str), true))), true)));
                }
                Task taskA = zm3Var.a(map);
                taskA.addOnSuccessListener((Executor) q23Var.mo70a(), new OnSuccessListener() { // from class: vb3
                    @Override // com.google.android.play.core.tasks.OnSuccessListener
                    public final void onSuccess(Object obj2) {
                        iu2 iu2Var2 = iu2Var;
                        List list = (List) obj2;
                        int iA = iu2Var2.b.a();
                        ArrayList arrayListE2 = iu2Var2.e();
                        int size2 = arrayListE2.size();
                        int i2 = 0;
                        while (i2 < size2) {
                            Object obj3 = arrayListE2.get(i2);
                            i2++;
                            File file3 = (File) obj3;
                            if (!list.contains(file3.getName()) && iu2.b(file3, true) != iA) {
                                iu2.g(file3);
                            }
                        }
                    }
                });
                taskA.addOnFailureListener((Executor) q23Var.mo70a(), ga3.zza);
            }
        });
    }
}
