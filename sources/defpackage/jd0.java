package defpackage;

import androidx.lifecycle.Observer;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class jd0 implements Observer {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Function1 b;

    public /* synthetic */ jd0(Function1 function1, byte b) {
        this.a = b;
        this.b = function1;
    }

    public final Function1 a() {
        byte b = this.a;
        Function1 function1 = this.b;
        switch (b) {
            case 0:
                return (hd0) function1;
            default:
                return function1;
        }
    }

    public final boolean equals(Object obj) {
        byte b = this.a;
        Function1 function1 = this.b;
        switch (b) {
            case 0:
                return (obj instanceof Observer) && (obj instanceof jd0) && ((hd0) function1) == ((jd0) obj).a();
            default:
                if ((obj instanceof Observer) && (obj instanceof jd0)) {
                    return function1.equals(((jd0) obj).a());
                }
                return false;
        }
    }

    public final int hashCode() {
        byte b = this.a;
        Function1 function1 = this.b;
        switch (b) {
            case 0:
                return ((hd0) function1).hashCode();
            default:
                return function1.hashCode();
        }
    }

    @Override // androidx.lifecycle.Observer
    public final /* synthetic */ void onChanged(Object obj) {
        byte b = this.a;
        Function1 function1 = this.b;
        switch (b) {
            case 0:
                ((hd0) function1).invoke(obj);
                break;
            default:
                function1.invoke(obj);
                break;
        }
    }
}
