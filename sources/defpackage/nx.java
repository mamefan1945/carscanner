package defpackage;

import android.util.Log;
import android.view.ViewGroup;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.g;
import java.util.ArrayList;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nx extends tq0 implements Function0 {
    public final /* synthetic */ byte b = 0;
    public final /* synthetic */ g c;
    public final /* synthetic */ Object d;
    public final /* synthetic */ ViewGroup e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public nx(g gVar, Object obj, ViewGroup viewGroup) {
        super(0);
        this.c = gVar;
        this.d = obj;
        this.e = viewGroup;
    }

    /* JADX WARN: Code duplicated, block: B:17:0x005d  */
    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        byte b = this.b;
        ViewGroup viewGroup = this.e;
        Object obj = this.d;
        g gVar = this.c;
        switch (b) {
            case 0:
                gVar.f.beginDelayedTransition(viewGroup, obj);
                break;
            default:
                ArrayList arrayList = gVar.c;
                de0 de0Var = gVar.f;
                if (arrayList.isEmpty()) {
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Animating to start");
                    }
                    Object obj2 = gVar.q;
                    obj2.getClass();
                    de0Var.b(obj2, new e8(gVar, viewGroup, (byte) 10));
                } else {
                    int size = arrayList.size();
                    int i = 0;
                    while (i < size) {
                        Object obj3 = arrayList.get(i);
                        i++;
                        if (!((px) obj3).a.g) {
                            if (FragmentManager.isLoggingEnabled(2)) {
                                Log.v(FragmentManager.TAG, "Completing animating immediately");
                            }
                            ij ijVar = new ij();
                            de0Var.j(((px) arrayList.get(0)).a.c, obj, ijVar, new k2(gVar, (byte) 11));
                            ijVar.a();
                        }
                    }
                    if (FragmentManager.isLoggingEnabled(2)) {
                        Log.v(FragmentManager.TAG, "Animating to start");
                    }
                    Object obj4 = gVar.q;
                    obj4.getClass();
                    de0Var.b(obj4, new e8(gVar, viewGroup, (byte) 10));
                }
                break;
        }
        return w82.INSTANCE;
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public nx(g gVar, ViewGroup viewGroup, Object obj) {
        super(0);
        this.c = gVar;
        this.e = viewGroup;
        this.d = obj;
    }
}
