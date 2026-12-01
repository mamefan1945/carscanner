package androidx.work;

import defpackage.ap;
import defpackage.jj1;
import defpackage.nb;
import defpackage.qw;
import defpackage.y40;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkQuery {
    public static final Companion Companion = new Companion(0);
    public final List a;
    public final List b;
    public final List c;
    public final List d;

    public WorkQuery(List list, List list2, List list3, List list4, int i, qw qwVar) {
        this((i & 1) != 0 ? y40.INSTANCE : list, (i & 2) != 0 ? y40.INSTANCE : list2, (i & 4) != 0 ? y40.INSTANCE : list3, (i & 8) != 0 ? y40.INSTANCE : list4);
    }

    public static final WorkQuery fromIds(List<UUID> list) {
        return Companion.fromIds(list);
    }

    public static final WorkQuery fromStates(List<? extends WorkInfo.State> list) {
        return Companion.fromStates(list);
    }

    public static final WorkQuery fromTags(List<String> list) {
        return Companion.fromTags(list);
    }

    public static final WorkQuery fromUniqueWorkNames(List<String> list) {
        return Companion.fromUniqueWorkNames(list);
    }

    public final List<UUID> getIds() {
        return this.a;
    }

    public final List<WorkInfo.State> getStates() {
        return this.d;
    }

    public final List<String> getTags() {
        return this.c;
    }

    public final List<String> getUniqueWorkNames() {
        return this.b;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final Companion Companion = new Companion(0);
        public final ArrayList a;
        public final ArrayList b;
        public final ArrayList c;
        public final ArrayList d;

        private Builder() {
            this.a = new ArrayList();
            this.b = new ArrayList();
            this.c = new ArrayList();
            this.d = new ArrayList();
        }

        public static final Builder fromIds(List<UUID> list) {
            return Companion.fromIds(list);
        }

        public static final Builder fromStates(List<? extends WorkInfo.State> list) {
            return Companion.fromStates(list);
        }

        public static final Builder fromTags(List<String> list) {
            return Companion.fromTags(list);
        }

        public static final Builder fromUniqueWorkNames(List<String> list) {
            return Companion.fromUniqueWorkNames(list);
        }

        public final Builder addIds(List<UUID> list) {
            list.getClass();
            ap.A(list, this.a);
            return this;
        }

        public final Builder addStates(List<? extends WorkInfo.State> list) {
            list.getClass();
            ap.A(list, this.d);
            return this;
        }

        public final Builder addTags(List<String> list) {
            list.getClass();
            ap.A(list, this.c);
            return this;
        }

        public final Builder addUniqueWorkNames(List<String> list) {
            list.getClass();
            ap.A(list, this.b);
            return this;
        }

        public final WorkQuery build() {
            ArrayList arrayList = this.a;
            boolean zIsEmpty = arrayList.isEmpty();
            ArrayList arrayList2 = this.d;
            ArrayList arrayList3 = this.c;
            ArrayList arrayList4 = this.b;
            if (!zIsEmpty || !arrayList4.isEmpty() || !arrayList3.isEmpty() || !arrayList2.isEmpty()) {
                return new WorkQuery(arrayList, arrayList4, arrayList3, arrayList2);
            }
            jj1.h("Must specify ids, uniqueNames, tags or states when building a WorkQuery");
            return null;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public final Builder fromIds(List<UUID> list) {
                list.getClass();
                Builder builder = new Builder(0);
                builder.addIds(list);
                return builder;
            }

            public final Builder fromStates(List<? extends WorkInfo.State> list) {
                list.getClass();
                Builder builder = new Builder(0);
                builder.addStates(list);
                return builder;
            }

            public final Builder fromTags(List<String> list) {
                list.getClass();
                Builder builder = new Builder(0);
                builder.addTags(list);
                return builder;
            }

            public final Builder fromUniqueWorkNames(List<String> list) {
                list.getClass();
                Builder builder = new Builder(0);
                builder.addUniqueWorkNames(list);
                return builder;
            }

            private Companion() {
            }
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final WorkQuery fromIds(UUID... uuidArr) {
            uuidArr.getClass();
            return new WorkQuery(nb.J(uuidArr), null, null, null, 14, null);
        }

        public final WorkQuery fromStates(WorkInfo.State... stateArr) {
            stateArr.getClass();
            return new WorkQuery(null, null, null, nb.J(stateArr), 7, null);
        }

        public final WorkQuery fromTags(String... strArr) {
            strArr.getClass();
            return new WorkQuery(null, null, nb.J(strArr), null, 11, null);
        }

        public final WorkQuery fromUniqueWorkNames(String... strArr) {
            strArr.getClass();
            return new WorkQuery(null, nb.J(strArr), null, null, 13, null);
        }

        private Companion() {
        }

        public final WorkQuery fromStates(List<? extends WorkInfo.State> list) {
            list.getClass();
            return new WorkQuery(null, null, null, list, 7, null);
        }

        public final WorkQuery fromIds(List<UUID> list) {
            list.getClass();
            return new WorkQuery(list, null, null, null, 14, null);
        }

        public final WorkQuery fromTags(List<String> list) {
            list.getClass();
            return new WorkQuery(null, null, list, null, 11, null);
        }

        public final WorkQuery fromUniqueWorkNames(List<String> list) {
            list.getClass();
            return new WorkQuery(null, list, null, null, 13, null);
        }
    }

    public static final WorkQuery fromIds(UUID... uuidArr) {
        return Companion.fromIds(uuidArr);
    }

    public static final WorkQuery fromStates(WorkInfo.State... stateArr) {
        return Companion.fromStates(stateArr);
    }

    public static final WorkQuery fromTags(String... strArr) {
        return Companion.fromTags(strArr);
    }

    public static final WorkQuery fromUniqueWorkNames(String... strArr) {
        return Companion.fromUniqueWorkNames(strArr);
    }

    public WorkQuery(List<UUID> list, List<String> list2, List<String> list3, List<? extends WorkInfo.State> list4) {
        list.getClass();
        list2.getClass();
        list3.getClass();
        list4.getClass();
        this.a = list;
        this.b = list2;
        this.c = list3;
        this.d = list4;
    }

    public WorkQuery() {
        this(null, null, null, null, 15, null);
    }
}
