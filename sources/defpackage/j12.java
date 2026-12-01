package defpackage;

import android.content.Context;
import android.graphics.Typeface;
import android.text.TextPaint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j12 extends l12 {
    public final /* synthetic */ Context a;
    public final /* synthetic */ TextPaint b;
    public final /* synthetic */ l12 c;
    public final /* synthetic */ k12 d;

    public j12(k12 k12Var, Context context, TextPaint textPaint, l12 l12Var) {
        this.d = k12Var;
        this.a = context;
        this.b = textPaint;
        this.c = l12Var;
    }

    @Override // defpackage.l12
    public final void a(int i) {
        this.c.a(i);
    }

    @Override // defpackage.l12
    public final void b(Typeface typeface, boolean z) {
        this.d.g(this.a, this.b, typeface);
        this.c.b(typeface, z);
    }
}
