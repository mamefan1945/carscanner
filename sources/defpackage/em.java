package defpackage;

import android.graphics.Typeface;
import com.google.android.material.chip.Chip;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class em extends l12 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ em(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // defpackage.l12
    public final void a(int i) {
        switch (this.a) {
            case 0:
                break;
            default:
                s12 s12Var = (s12) this.b;
                s12Var.e = true;
                r12 r12Var = (r12) s12Var.f.get();
                if (r12Var != null) {
                    r12Var.onTextSizeChange();
                }
                break;
        }
    }

    @Override // defpackage.l12
    public final void b(Typeface typeface, boolean z) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                Chip chip = (Chip) obj;
                im imVar = chip.a;
                chip.setText(imVar.E0 ? imVar.F : chip.getText());
                chip.requestLayout();
                chip.invalidate();
                break;
            default:
                if (!z) {
                    s12 s12Var = (s12) obj;
                    s12Var.e = true;
                    r12 r12Var = (r12) s12Var.f.get();
                    if (r12Var != null) {
                        r12Var.onTextSizeChange();
                    }
                    break;
                }
                break;
        }
    }

    private final void c(int i) {
    }
}
