package defpackage;

import androidx.core.util.Consumer;
import androidx.window.embedding.EmbeddedActivityWindowInfo;
import androidx.window.embedding.OverlayInfo;
import androidx.window.layout.WindowLayoutInfo;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class r2 implements Consumer {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ae1 b;

    public /* synthetic */ r2(ae1 ae1Var, byte b) {
        this.a = b;
        this.b = ae1Var;
    }

    @Override // androidx.core.util.Consumer
    public final void accept(Object obj) {
        byte b = this.a;
        ae1 ae1Var = this.b;
        switch (b) {
            case 0:
                ae1Var.j((EmbeddedActivityWindowInfo) obj);
                break;
            case 1:
                ae1Var.j((OverlayInfo) obj);
                break;
            case 2:
                ae1Var.j((List) obj);
                break;
            default:
                ae1Var.j((WindowLayoutInfo) obj);
                break;
        }
    }
}
