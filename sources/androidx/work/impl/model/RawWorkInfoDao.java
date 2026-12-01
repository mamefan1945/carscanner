package androidx.work.impl.model;

import androidx.lifecycle.LiveData;
import androidx.sqlite.db.SupportSQLiteQuery;
import java.util.List;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface RawWorkInfoDao {
    List getWorkInfoPojos(SupportSQLiteQuery supportSQLiteQuery);

    Flow getWorkInfoPojosFlow(SupportSQLiteQuery supportSQLiteQuery);

    LiveData getWorkInfoPojosLiveData(SupportSQLiteQuery supportSQLiteQuery);
}
