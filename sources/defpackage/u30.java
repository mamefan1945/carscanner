package defpackage;

import android.os.IBinder;
import androidx.window.embedding.SplitInfo;
import androidx.window.embedding.c;
import androidx.window.embedding.d;
import androidx.window.extensions.embedding.ActivityStack;
import androidx.window.extensions.embedding.SplitAttributes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u30 {
    public final /* synthetic */ d a;

    public u30(d dVar) {
        this.a = dVar;
    }

    public final SplitInfo a(androidx.window.extensions.embedding.SplitInfo splitInfo) {
        splitInfo.getClass();
        c cVar = this.a.b;
        ActivityStack primaryActivityStack = splitInfo.getPrimaryActivityStack();
        primaryActivityStack.getClass();
        cVar.getClass();
        androidx.window.embedding.ActivityStack activityStackE = c.e(primaryActivityStack);
        ActivityStack secondaryActivityStack = splitInfo.getSecondaryActivityStack();
        secondaryActivityStack.getClass();
        cVar.getClass();
        androidx.window.embedding.ActivityStack activityStackE2 = c.e(secondaryActivityStack);
        SplitAttributes splitAttributes = splitInfo.getSplitAttributes();
        splitAttributes.getClass();
        androidx.window.embedding.SplitAttributes splitAttributesH = d.h(splitAttributes);
        IBinder token = splitInfo.getToken();
        token.getClass();
        return new SplitInfo(activityStackE, activityStackE2, splitAttributesH, token);
    }
}
