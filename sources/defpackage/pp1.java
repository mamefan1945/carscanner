package defpackage;

import androidx.window.extensions.embedding.SplitAttributes;
import androidx.window.extensions.embedding.SplitInfo;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pp1 extends tq0 implements Function0 {
    public final /* synthetic */ qp1 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public pp1(qp1 qp1Var) {
        super(0);
        this.b = qp1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = this.b.b().getMethod("updateSplitAttributes", SplitInfo.Token.class, SplitAttributes.class);
        yj1 yj1Var = yj1.INSTANCE;
        method.getClass();
        yj1Var.getClass();
        return Boolean.valueOf(Modifier.isPublic(method.getModifiers()));
    }
}
