package defpackage;

import java.util.Iterator;
import kotlin.jvm.functions.Function1;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class a12 implements Sequence {
    public final /* synthetic */ byte a;
    public final Sequence b;
    public final Function1 c;

    public a12(Sequence sequence, Function1 function1, byte b) {
        this.a = b;
        sequence.getClass();
        switch (b) {
            case 1:
                this.b = sequence;
                this.c = function1;
                break;
            default:
                this.b = sequence;
                this.c = function1;
                break;
        }
    }

    @Override // kotlin.sequences.Sequence
    public final Iterator iterator() {
        switch (this.a) {
            case 0:
                return new j90(this);
            default:
                return new r42(this);
        }
    }
}
