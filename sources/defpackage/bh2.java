package defpackage;

import androidx.room.EntityInsertAdapter;
import androidx.sqlite.SQLiteStatement;
import androidx.work.Data;
import androidx.work.impl.model.WorkProgress;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bh2 extends EntityInsertAdapter {
    @Override // androidx.room.EntityInsertAdapter
    public final void bind(SQLiteStatement sQLiteStatement, Object obj) {
        WorkProgress workProgress = (WorkProgress) obj;
        sQLiteStatement.getClass();
        workProgress.getClass();
        sQLiteStatement.mo10bindText(1, workProgress.getWorkSpecId());
        sQLiteStatement.mo6bindBlob(2, Data.Companion.toByteArrayInternalV1(workProgress.getProgress()));
    }

    @Override // androidx.room.EntityInsertAdapter
    public final String createQuery() {
        return "INSERT OR REPLACE INTO `WorkProgress` (`work_spec_id`,`progress`) VALUES (?,?)";
    }
}
