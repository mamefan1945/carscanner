package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xs0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ bt0 b;

    public /* synthetic */ xs0(bt0 bt0Var, byte b) {
        this.a = b;
        this.b = bt0Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        bt0 bt0Var = this.b;
        switch (b) {
            case 0:
                l10 l10Var = bt0Var.c;
                if (l10Var != null) {
                    l10Var.setListSelectionHidden(true);
                    l10Var.requestLayout();
                }
                break;
            default:
                l10 l10Var2 = bt0Var.c;
                if (l10Var2 != null && l10Var2.isAttachedToWindow() && bt0Var.c.getCount() > bt0Var.c.getChildCount() && bt0Var.c.getChildCount() <= bt0Var.m) {
                    bt0Var.z.setInputMethodMode(2);
                    bt0Var.b();
                    break;
                }
                break;
        }
    }
}
