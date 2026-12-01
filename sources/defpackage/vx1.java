package defpackage;

import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface vx1 {
    public static final ux1 Companion = ux1.a;

    sx1 c(WorkSpec workSpec);

    sx1 e(WorkGenerationalId workGenerationalId);

    boolean i(WorkGenerationalId workGenerationalId);

    sx1 k(WorkGenerationalId workGenerationalId);

    List remove(String str);
}
