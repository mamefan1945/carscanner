package defpackage;

import java.util.Iterator;
import kotlin.Function;
import kotlin.jvm.functions.Function0;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class zx implements Sequence {
    public final /* synthetic */ byte a = 1;
    public final Object b;
    public final Function c;

    public zx(Function0 function0, Function1 function1) {
        function1.getClass();
        this.b = function0;
        this.c = function1;
    }

    @Override // kotlin.sequences.Sequence
    public final Iterator iterator() {
        switch (this.a) {
            case 0:
                return new yx(this);
            case 1:
                return new j90(this);
            default:
                return new uf0(this);
        }
    }

    public zx(a12 a12Var, vs1 vs1Var) {
        this.b = a12Var;
        this.c = vs1Var;
    }

    public zx(CharSequence charSequence, Function2 function2) {
        charSequence.getClass();
        this.b = charSequence;
        this.c = function2;
    }
}
