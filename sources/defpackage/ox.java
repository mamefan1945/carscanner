package defpackage;

import android.util.Log;
import android.view.ViewGroup;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.g;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ox extends tq0 implements Function0 {
    public final /* synthetic */ g b;
    public final /* synthetic */ ViewGroup c;
    public final /* synthetic */ Object d;
    public final /* synthetic */ oj1 e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ox(g gVar, ViewGroup viewGroup, Object obj, oj1 oj1Var) {
        super(0);
        this.b = gVar;
        this.c = viewGroup;
        this.d = obj;
        this.e = oj1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Attempting to create TransitionSeekController");
        }
        g gVar = this.b;
        de0 de0Var = gVar.f;
        ViewGroup viewGroup = this.c;
        Object obj = this.d;
        Object objD = de0Var.d(viewGroup, obj);
        gVar.q = objD;
        if (objD == null) {
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "TransitionSeekController was not created.");
            }
            gVar.r = true;
        } else {
            this.e.element = new nx(gVar, obj, viewGroup);
            if (FragmentManager.isLoggingEnabled(2)) {
                Log.v(FragmentManager.TAG, "Started executing operations from " + gVar.d + " to " + gVar.e);
            }
        }
        return w82.INSTANCE;
    }
}
