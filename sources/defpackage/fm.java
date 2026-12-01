package defpackage;

import android.graphics.Outline;
import android.graphics.Path;
import android.graphics.RectF;
import android.view.View;
import android.view.ViewOutlineProvider;
import com.google.android.material.chip.Chip;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fm extends ViewOutlineProvider {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ fm(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.ViewOutlineProvider
    public final void getOutline(View view, Outline outline) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                im imVar = ((Chip) obj).a;
                if (imVar == null) {
                    outline.setAlpha(qf.HUE_RED);
                } else {
                    imVar.getOutline(outline);
                }
                break;
            case 1:
                cu1 cu1Var = (cu1) obj;
                if (cu1Var.c != null && !cu1Var.d.isEmpty()) {
                    RectF rectF = cu1Var.d;
                    outline.setRoundRect((int) rectF.left, (int) rectF.top, (int) rectF.right, (int) rectF.bottom, cu1Var.g);
                    break;
                }
                break;
            default:
                Path path = ((du1) obj).e;
                if (!path.isEmpty()) {
                    outline.setPath(path);
                }
                break;
        }
    }
}
